using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TodoList.Commands;
using TodoList.Commands.Base;
using TodoList.Models;
using TodoList.Services;
using TodoList.VIewModels.Base;

namespace TodoList.VIewModels.Views
{
    internal class MainWindowViewModel : ViewModel
    {
        private readonly MongoDbService _mongoDbService;
        private string _taskTitle;
        private string _taskDescription;
        private string _taskStatus;
        private short _tasksCount;
        private bool _isLoading;
        private TaskItem _selectedTask;
        private List<TaskItem> _completedTasks;
        private List<TaskItem> _uncompletedTasks;
        private int _TasksCompletedCount;
        private int _TasksUncompletedCount;
        private string _SearchText;
        private IEnumerable<ISeries> _pieSeries;
        private ObservableCollection<TaskItem> _FilteredTasksSearch;

        public List<TaskItem> CompletedTasks { get => _completedTasks; set => Set(ref  _completedTasks, value); }
        public List<TaskItem> UncompletedTasks { get => _uncompletedTasks; set => Set(ref _uncompletedTasks, value); }
        public string TaskTitle { get => _taskTitle; set => Set(ref _taskTitle, value); }
        public string TaskDescription { get => _taskDescription; set => Set(ref _taskDescription, value); }
        public string TaskStatus { get => _taskStatus; set => Set(ref _taskStatus, value); }
        public bool IsLoading { get => _isLoading; set => Set(ref _isLoading, value); }
        public TaskItem Selectedtask { get => _selectedTask; set => Set(ref _selectedTask, value); }
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public int TasksCompletedCount { get => _TasksCompletedCount; set => Set(ref _TasksCompletedCount, value); }
        public int TasksUncompletedCount { get => _TasksUncompletedCount; set => Set(ref _TasksUncompletedCount, value); }
        public short TasksCount { get => _tasksCount; set => Set(ref _tasksCount, value); }
        public string SearchText { get => _SearchText; set { Set(ref _SearchText, value); FilterTasks(); } }
        public IEnumerable<ISeries> PieSeries { get => _pieSeries; set => Set(ref _pieSeries, value); }
        public ObservableCollection<TaskItem> FilteredTasksSearch { get => _FilteredTasksSearch; set => Set(ref _FilteredTasksSearch, value); }

        public ICommand LoadTasksCommand { get; }
        public ICommand AddTasksCommand { get; }
        public ICommand ToggleTaskCommad { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand DeleteCompletedTaskCommand { get; }
        public ICommand CloseAppCommand { get; }
        public ICommand CancellationActionCommand { get; }
        public ICommand SearchTaskCommand { get; }
        public ICommand ClearSearchCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand FullScreenCommand { get; }

        public MainWindowViewModel()
        {
            _mongoDbService = new MongoDbService();
            Tasks = new ObservableCollection<TaskItem>();
            CompletedTasks = new List<TaskItem>();
            UncompletedTasks = new List<TaskItem>();
            FilteredTasksSearch = Tasks;
            PieSeries = new List<PieSeries<double>>
            {
                new PieSeries<double>
                {
                    Values = new double[] { 1 },
                    Name = "Загрузка...",
                    Fill = new SolidColorPaint(SKColors.Gray)
                }
            };

            LoadTasksCommand = new AsyncRelayCommand(async _ => await LoadTasksAsync());
            AddTasksCommand = new AsyncRelayCommand(async _ => await AddTodoAsync(), _ => CanAddTask());
            ToggleTaskCommad = new AsyncRelayCommand(async param => await ToggleTaskAsync(param?.ToString()));
            DeleteTaskCommand = new AsyncRelayCommand(async param => await DeleteTaskAsync(param?.ToString()));
            DeleteCompletedTaskCommand = new AsyncRelayCommand(async _ => await DeleteCompletedTaskAsync());
            CloseAppCommand = new RelayCommand(_ => Application.Current.Shutdown());
            CancellationActionCommand = new RelayCommand(_ => CancellationActionTask());
            SearchTaskCommand = new RelayCommand(_ => FilterTasks());
            ClearSearchCommand = new RelayCommand(_ => ClearSearch());
            EditTaskCommand = new AsyncRelayCommand(async param => await EditTaskAsync(param?.ToString()));
            FullScreenCommand = new RelayCommand(_ => ToggleFullScreen());

            _ = LoadTasksAsync();
        }
        private void ToggleFullScreen()
        {
            var window = Application.Current.MainWindow;
            if (window.WindowState == WindowState.Normal)
                window.WindowState = WindowState.Maximized;
            else
                window.WindowState = WindowState.Normal;
        }

        private void FilterTasks()
        {
            if (String.IsNullOrWhiteSpace(SearchText))
            {
                FilteredTasksSearch = new ObservableCollection<TaskItem>(Tasks);
            }
            else
            {
                List<TaskItem> filtered = Tasks.Where(task => task.Title.ToLower().Contains(SearchText.ToLower()) || (task.Description.ToLower() != null && task.Description.ToLower().Contains(SearchText.ToLower()))).ToList();

                FilteredTasksSearch = new ObservableCollection<TaskItem>(filtered);
            }
            OnPropertyChanged(nameof(FilteredTasksSearch));
        }
        private async Task EditTaskAsync(string taskId)
        {
            if (string.IsNullOrEmpty(taskId)) return;

            try
            {
                MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.ShowOverlay();
                mainWindow?.ApplyBlur(true);

                TaskItem taskToEdit = Tasks.FirstOrDefault(t => t.Id == taskId);
                if (taskToEdit == null) return;

                TaskItem taskCopy = new TaskItem
                {
                    Id = taskToEdit.Id,
                    Title = taskToEdit.Title,
                    Description = taskToEdit.Description,
                    Priority = taskToEdit.Priority,
                    IsCompleted = taskToEdit.IsCompleted,
                    CreatedAt = taskToEdit.CreatedAt,
                    CompletedAt = taskToEdit.CompletedAt
                };

                EditTaskWindowViewModel editViewModel = new EditTaskWindowViewModel(taskCopy);
                EditTaskWindow editWindow = new EditTaskWindow(editViewModel);
                editWindow.Owner = Application.Current.MainWindow;

                if (editWindow.ShowDialog() == true)
                {
                    await _mongoDbService.UpdateTaskAsync(taskCopy);
                    await LoadTasksAsync();
                }
                mainWindow?.ApplyBlur(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.HideOverlay();
            }
        }
        private void CancellationActionTask()
        {
            TaskTitle = String.Empty;
            TaskDescription = String.Empty;

            OnPropertyChanged(nameof(TaskTitle));
            OnPropertyChanged(nameof(TaskDescription));
        }

        public void ClearSearch()
        {
            SearchText = String.Empty;
            FilterTasks();

            OnPropertyChanged(nameof(SearchText));
        }

        private void UpdateFilteredLists()
        {
            CompletedTasks = Tasks.Where(task => task.IsCompleted).ToList();
            UncompletedTasks = Tasks.Where(task =>  !task.IsCompleted).ToList();
            TasksCompletedCount = CompletedTasks.Count;
            TasksUncompletedCount = UncompletedTasks.Count;
            int total = Tasks.Count;

            if (total > 0)
            {
                double completedPercent = (double)TasksCompletedCount / total * 100;
                double uncompletedPercent = (double)TasksUncompletedCount / total * 100;
            }

            UpdatePieChart();

            OnPropertyChanged(nameof(CompletedTasks));
            OnPropertyChanged(nameof(UncompletedTasks));
            OnPropertyChanged(nameof(TasksCompletedCount));
            OnPropertyChanged(nameof(TasksUncompletedCount));
        }

        private void UpdatePieChart()
        {
            try
            {
                int total = Tasks.Count;

                if (total == 0)
                {
                    PieSeries = new List<PieSeries<double>>
                    {
                        new PieSeries<double>
                        {
                            Values = new double[] { 1 },
                            Name = "Нет задач",
                            Fill = new SolidColorPaint(SKColors.Gray)
                        }
                    };
                }
                else
                {
                    int completed = Math.Max(0, TasksCompletedCount);
                    int uncompleted = Math.Max(0, TasksUncompletedCount);

                    if (completed == 0 && uncompleted == 0)
                    {
                        completed = 1;
                    }

                    var series = new List<PieSeries<double>>();

                    if (completed > 0)
                    {
                        series.Add(new PieSeries<double>
                        {
                            Values = new double[] { completed },
                            Name = $"Выполненные ({completed})",
                            Fill = new SolidColorPaint(SKColors.ForestGreen),
                            Pushout = 10
                        });
                    }

                    if (uncompleted > 0)
                    {
                        series.Add(new PieSeries<double>
                        {
                            Values = new double[] { uncompleted },
                            Name = $"Невыполненные ({uncompleted})",
                            Fill = new SolidColorPaint(SKColors.OrangeRed)
                        });
                    }

                    PieSeries = series;
                }

                OnPropertyChanged(nameof(PieSeries));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdatePieChart: {ex.Message}");
                PieSeries = new List<PieSeries<double>>
                {
                    new PieSeries<double>
                    {
                        Values = new double[] { 1 },
                        Name = "Ошибка загрузки",
                        Fill = new SolidColorPaint(SKColors.Gray)
                    }
                };
            }
        }

        private async Task LoadTasksAsync()
        {
            try
            {
                IsLoading = true;
                var todos = await _mongoDbService.GetAllTasksAsync();

                Tasks.Clear();
                foreach (var todo in todos)
                {
                    Tasks.Add(todo);
                }
                TasksCount = (short)Tasks.Count;

                OnPropertyChanged(nameof(TasksCount));
                UpdateFilteredLists();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanAddTask()
        {
            return !string.IsNullOrWhiteSpace(TaskTitle);
        }

        private async Task AddTodoAsync()
        {
            try
            {
                IsLoading = true;

                var todo = new TaskItem
                {
                    Title = TaskTitle,
                    Description = TaskDescription ?? "",
                    Priority = TaskStatus ?? "Средний"
                };

                await _mongoDbService.AddTaskASync(todo);

                TaskTitle = String.Empty;
                TaskDescription = String.Empty;;

                OnPropertyChanged(nameof(TaskTitle));
                OnPropertyChanged(nameof(TaskDescription));
                OnPropertyChanged(nameof(FilterTasks));

                await LoadTasksAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ToggleTaskAsync(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                try
                {
                    IsLoading = true;
                    await _mongoDbService.ToggleStatusTaskAsync(id);
                    await LoadTasksAsync();

                    OnPropertyChanged(nameof(FilteredTasksSearch));
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private async Task DeleteTaskAsync(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                try
                {
                    IsLoading = true;
                    await _mongoDbService.DeleteOneTaskAsync(id);
                    await LoadTasksAsync();

                    OnPropertyChanged(nameof(FilterTasks));
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private async Task DeleteCompletedTaskAsync()
        {
            try 
            {
                IsLoading = true;
                await _mongoDbService.DeleteAllCompletedTasksAsync();
                await LoadTasksAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}