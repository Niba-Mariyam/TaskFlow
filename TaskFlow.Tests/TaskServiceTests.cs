using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Api;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;
using TaskFlow.Api.Services;

namespace TaskFlow.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task CreateTask_ValidInput_StartAsTodo()
        {
            //Arrange
            using var db = TestDb.Create();
            var project=new Project { ProjectName = "Test Project" };
            db.Projects.Add(project);
            await db.SaveChangesAsync();

            var service = new TaskService(db, NullLogger<TaskService>.Instance, Options.Create(new PaginationOptions()));

            //Act
            var created = await service.CreateTaskAsync(project.ProjectId, new CreateTaskDto { TaskName = "Write tests" });

            //Assert
            Assert.NotNull(created);
            Assert.Equal(TaskItemStatus.Todo, created!.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(999)]
        public async Task CreateTask_ProjectDoesNotExist_ReturnNull(int projectId)
        {
            //Arrange
            using var db = TestDb.Create();
            var service = new TaskService(db, NullLogger<TaskService>.Instance, Options.Create(new PaginationOptions()));

            //Act
            var result=await service.CreateTaskAsync(projectId, new CreateTaskDto { TaskName = "Task 1" });

            //
            Assert.Null(result);
        }

        [Fact]
        public async Task GetTaskById_AfterDelete_ReturnsNull()
        { 
            //Arrange
            using var db=TestDb.Create();
            var project = new Project { ProjectName = "Test Project" };
            db.Projects.Add(project);
            await db.SaveChangesAsync();

            var task = new TaskItem { TaskName = "Task to be deleted",ProjectId=project.ProjectId };
            db.TaskItems.Add(task);
            await db.SaveChangesAsync();

            var service = new TaskService(db, NullLogger<TaskService>.Instance, Options.Create(new PaginationOptions()));


            //Act
            await service.DeleteTaskAsync(task.TaskItemId);
            var result = await service.GetTaskByIdAsync(task.TaskItemId);

            //Assert
            Assert.Null(result);
        }
    }
}
