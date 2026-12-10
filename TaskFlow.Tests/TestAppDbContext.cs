using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Api.Data;
using TaskFlow.Api.Entities;

namespace TaskFlow.Tests
{
    public class TestAppDbContext:AppDbContext
    {
        public TestAppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // SQLite cannot generate a rowversion, so allow it to be empty in tests
            modelBuilder.Entity<TaskItem>().Property(t => t.RowVersion).IsRequired(false);
        }
    }
}
