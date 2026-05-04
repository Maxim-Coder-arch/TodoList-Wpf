using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Models;

namespace TodoList.Services
{
    public class MongoDbService
    {
        public readonly IMongoCollection<TaskItem> _todos;

        public MongoDbService()
        {
            string connectionString = "mongodb+srv://maximnovikov2206_db_user:mTxYEz5PIDMx9Wtw@cluster0.pxlp4as.mongodb.net/?appName=Cluster0";
            string databaseName = "TodoList_Wpf";
            string collectionName = "Todos";

            MongoClient client = new MongoClient(connectionString);
            IMongoDatabase database = client.GetDatabase(databaseName);
            _todos = database.GetCollection<TaskItem>(collectionName);
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            return await _todos.Find(_ => true).ToListAsync();
        }

        public async Task<List<TaskItem>> GetActiveTasksAsync()
        {
            return await _todos.Find(item => !item.IsCompleted).ToListAsync();
        }

        public async Task<List<TaskItem>> GetCompletedTasksAsync()
        {
            return await _todos.Find(item =>  item.IsCompleted).ToListAsync();
        }

        public async Task AddTaskASync(TaskItem task)
        {
            task.CreatedAt = DateTime.Now;
            task.IsCompleted = false;
            await _todos.InsertOneAsync(task);
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            FilterDefinition<TaskItem> filter = Builders<TaskItem>.Filter.Eq(item => item.Id, task.Id);
            await _todos.ReplaceOneAsync(filter, task);
        }

        public async Task ToggleStatusTaskAsync(string id)
        {
            var task = await _todos.Find(item => item.Id == id).FirstOrDefaultAsync();
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                task.CompletedAt = DateTime.Now;
                await UpdateTaskAsync(task);
            }
        }

        public async Task DeleteOneTaskAsync(string id)
        {
            FilterDefinition<TaskItem> filter = Builders<TaskItem>.Filter.Eq(item => item.Id, id);
            await _todos.DeleteOneAsync(filter);
        }

        public async Task DeleteAllCompletedTasksAsync()
        {
            await _todos.DeleteManyAsync(item => item.IsCompleted);
        }
    }
}