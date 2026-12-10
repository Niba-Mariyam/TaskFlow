using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TaskFlow.Api.DTOs;

namespace TaskFlow.Tests
{
    public class ValidationTest
    {
        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData(null)]
        public void CreateTaskDto_MissingTitle_IsInvalid(string? title)
        {
            //Arrange
            var dto = new CreateTaskDto { TaskName=title! };
            var result = new List<ValidationResult>();

            //Act
            var isValid = Validator.TryValidateObject(
                dto, new ValidationContext(dto), result, validateAllProperties: true);
            //Assert
            Assert.False(isValid);
        }

        [Fact]
        public void CreateTaskDto_ValidTitle_IsValid()
        {
            var dto = new CreateTaskDto { TaskName = "Fix login bug" };
            var result = new List<ValidationResult>();

            var isValid=Validator.TryValidateObject(
                dto,new ValidationContext(dto),result,validateAllProperties: true);

            Assert.True(isValid);

        }
    }
}
