using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Api.Entities;
using TaskFlow.Api.Services;

namespace TaskFlow.Tests
{
    public class ProjectServiceTests
    {
        [Fact]
        public async Task MergeProjects_MovetasksAndDeleteSource()
        {
            //Arrange
            using var db = TestDb.Create();
            var source = new Project { ProjectName = "Source" };
            var target = new Project { ProjectName = "Target" };
            db.Projects.AddRange(source, target);
            await db.SaveChangesAsync();

            db.TaskItems.Add(new TaskItem { TaskName = "T1", ProjectId = source.ProjectId });
            db.TaskItems.Add(new TaskItem { TaskName = "T2", ProjectId = source.ProjectId });
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();
            var service = new ProjectService(db, NullLogger<ProjectService>.Instance);

            //Act
            var result=await service.MergeProjectsAsync(source.ProjectId,target.ProjectId);

            //Assert
            Assert.True(result);
            Assert.Equal(2, db.TaskItems.Count(t => t.ProjectId == target.ProjectId));
            Assert.False(db.Projects.Any(p => p.ProjectId == source.ProjectId));

        }
    }
}
