using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using SQLitePCL;
using WineFinder.Models;

namespace WineFinder.Database
{
    public class DatabaseContext
    {
        
        private readonly SQLiteAsyncConnection _connection;

        public DatabaseContext(string dbPath) 
        { 
            _connection = new SQLiteAsyncConnection(dbPath);
            InitializeAsync().GetAwaiter().GetResult();
        }

        private async Task InitializeAsync()
        {
            await _connection.CreateTableAsync<User>();
            await _connection.CreateTableAsync<Wine>();
            await _connection.CreateTableAsync<Shop>();
        }

        public SQLiteAsyncConnection Connection => _connection;
    }
}
