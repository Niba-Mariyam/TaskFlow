using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Api.Data;

namespace TaskFlow.Tests
{
    public static class TestDb
    {
        public static AppDbContext Create()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                             .UseSqlite(connection)
                             .Options;

            var db = new TestAppDbContext(options);
            db.Database.EnsureCreated();
            return db;
        }
    }
}
