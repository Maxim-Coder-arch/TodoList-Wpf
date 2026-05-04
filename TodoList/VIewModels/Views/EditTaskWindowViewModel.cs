using System.Linq;
using System.Windows;
using System.Windows.Input;
using TodoList.Commands.Base;
using TodoList.Models;
using TodoList.VIewModels.Base;

namespace TodoList.VIewModels.Views
{
    public class EditTaskWindowViewModel : ViewModel
    {
        private TaskItem _editingTask;
        private string _title;
        private string _description;
        private string _priority;
        private string _status;

        public string Title
        {
            get => _title;
            set => Set(ref _title, value);
        }

        public string Description
        {
            get => _description;
            set => Set(ref _description, value);
        }

        public string Priority
        {
            get => _priority;
            set => Set(ref _priority, value);
        }

        public string Status
        {
            get => _status;
            set => Set(ref _status, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EditTaskWindowViewModel(TaskItem task)
        {
            _editingTask = task;

            Title = task.Title;
            Description = task.Description ?? "";
            Priority = task.Priority;
            Status = task.IsCompleted ? "Выполнена" : "Не выполнена";

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private void Save()
        {
            _editingTask.Title = Title;
            _editingTask.Description = Description;
            _editingTask.Priority = Priority;
            _editingTask.IsCompleted = (Status == "Выполнена");

            if (Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.DataContext == this) is Window window)
            {
                window.DialogResult = true;
                window.Close();
            }
        }

        private void Cancel()
        {
            if (Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.DataContext == this) is Window window)
            {
                window.DialogResult = false;
                window.Close();
            }
        }
    }
}