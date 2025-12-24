using AutoMapper;
using Moq;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;
using ToDoApp.Domain.Entities;
using TodoWeb.DataAccess.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TodoWeb.Service.Tests
{
    public class CourseServiceTests
    {
        private Mock<ICourseRepository> _courseRepositoryMock;
        private Mock<IMapper> _mapperMock;
        private CourseService _courseService;

        public CourseServiceTests()
        {
            _courseRepositoryMock = new Mock<ICourseRepository>();
            _mapperMock = new Mock<IMapper>();
            _courseService = new CourseService(_mapperMock.Object, _courseRepositoryMock.Object);

        }

        [Fact] // helps xUnit identity as test 
        public async Task Post_WithNonExistentCourse_ReturnCreatedCourseViewModelAsync()
        {
            // Arrange
            var inputCourse = new CourseCreateModel
            {
                Name = "New Course",
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetCoursebyName(It.IsAny<string>())).ReturnsAsync(() => null);

            var expectedCourse = new Course
            {
                Id = 9999,
                Name = "Input Course Name",
                StartDate = inputCourse.StartDate,
            };
            _mapperMock.Setup(mapper => mapper.Map<Course>(inputCourse)).Returns(expectedCourse);

            var expectedCourseViewModel = new CourseViewModel
            {
                CourseId = expectedCourse.Id,
                CourseName = expectedCourse.Name,
                StartDate = expectedCourse.StartDate,
            };
            _mapperMock.Setup(mapper => mapper.Map<CourseViewModel>(expectedCourse)).Returns(expectedCourseViewModel);
            _courseRepositoryMock.Setup(repo => repo.AddAsync(expectedCourse)).ReturnsAsync(expectedCourse.Id);

            // Act
            var result = await _courseService.Post(inputCourse);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task Post_WithExistingCourse_ThrowsInvalidOperationException()
        {
            // Arrange
            const string courseName = "Existing Course";
            var inputCourse = new CourseCreateModel
            {
                Name = courseName,
                StartDate = DateTime.Now
            };

            var existingCourse = new Course
            {
                Id = 9999,
                Name = courseName,
                StartDate = inputCourse.StartDate,
            };

            _courseRepositoryMock.Setup(repo => repo.GetCoursebyName(courseName)).ReturnsAsync(existingCourse);
            _mapperMock.Setup(mapper => mapper.Map<Course>(inputCourse)).Returns(existingCourse);
            _courseRepositoryMock.Setup(repo => repo.AddAsync(existingCourse)).ReturnsAsync(existingCourse.Id);

            // Act
            var result = async () => await _courseService.Post(inputCourse);

            // Assert
            var excception = await Assert.ThrowsAsync<InvalidOperationException>(result);
            Assert.Equal($"Course with name '{courseName}' already exists.", excception.Message);
            _mapperMock.Verify(m => m.Map<Course>(inputCourse), Times.Never);
            _courseRepositoryMock.Verify(m => m.AddAsync(It.IsAny<Course>()), Times.Never);
        }

        [Fact]
        public async Task Update_WithValidInput_ReturnCreatedCourseViewModel()
        {
            // Arrange
            var inputCourse = new CourseUpdateModel
            {
                Id = 9999,
                Name = "Update Course",
                StartDate = DateTime.Now,
            };

            var expectedCourseBeforeUpdate = new Course
            {
                Id = 9998,
                Name = "Before Update",
                StartDate = DateTime.Now,
                Status = Status.NotStarted
            };

            var expectedCourseViewModel = new CourseViewModel
            {
                CourseId = inputCourse.Id,
                CourseName = inputCourse.Name,
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetByIdAsync(inputCourse.Id)).ReturnsAsync(expectedCourseBeforeUpdate);
            _mapperMock.Setup(mapper => mapper.Map<Course>(inputCourse)).Returns(expectedCourseBeforeUpdate);
            _mapperMock.Setup(mapper => mapper.Map<CourseViewModel>(inputCourse)).Returns(expectedCourseViewModel);
            _mapperMock.Setup(mapper => mapper.Map(inputCourse, expectedCourseBeforeUpdate)).Verifiable();
            _courseRepositoryMock.Setup(repo => repo.UpdateAsync(expectedCourseBeforeUpdate)).Verifiable();

            // Act
            var result = await _courseService.Update(inputCourse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.CourseId, inputCourse.Id);
            _mapperMock.Verify();
            _courseRepositoryMock.Verify();
        }

        [Fact]
        public async Task Update_WithDeletedCourse_ThrowsInvalidOperationException()
        {
            // Arrange
            var inputCourse = new CourseUpdateModel
            {
                Id = 9999,
                Name = "Update Course",
                StartDate = DateTime.Now,
            };

            var expectedCourseBeforeUpdate = new Course
            {
                Id = 9998,
                Name = "Before Update",
                StartDate = DateTime.Now,
                Status = Status.Deleted,
            };

            var expectedCourseViewModel = new CourseViewModel
            {
                CourseId = inputCourse.Id,
                CourseName = inputCourse.Name,
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetByIdAsync(inputCourse.Id)).ReturnsAsync(expectedCourseBeforeUpdate);
            _mapperMock.Setup(mapper => mapper.Map<Course>(inputCourse)).Returns(expectedCourseBeforeUpdate);
            _mapperMock.Setup(mapper => mapper.Map<CourseViewModel>(expectedCourseBeforeUpdate)).Returns(expectedCourseViewModel);
            _mapperMock.Setup(mapper => mapper.Map(inputCourse, expectedCourseBeforeUpdate)).Verifiable(Times.Never);
            _courseRepositoryMock.Setup(repo => repo.UpdateAsync(expectedCourseBeforeUpdate)).Verifiable(Times.Never);
            // Act
            var result = async () => await _courseService.Update(inputCourse); // return delegate Task

            // Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(result);
            Assert.Equal("Course not found or has been deleted.", exception.Message);
            _mapperMock.Verify();
            _courseRepositoryMock.Verify();
        }

        [Theory]
        [MemberData(nameof(NoneExistentCourse))]
        public async Task Update_WithNonExistentOrDeletedCourse_ThrowsInvalidOperationException(Course? courseFromDb)
        {
            // Arrange
            var inputCourse = new CourseUpdateModel
            {
                Id = 9999,
                Name = "Update Course",
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetByIdAsync(inputCourse.Id)).ReturnsAsync(courseFromDb);
            _mapperMock.Setup(mapper => mapper.Map(inputCourse, courseFromDb));
            _courseRepositoryMock.Setup(repo => repo.UpdateAsync(courseFromDb!));

            // Act, Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await _courseService.Update(inputCourse));
            Assert.Equal("Course not found or has been deleted.", exception.Message);
            _mapperMock.Verify(mapper => mapper.Map(inputCourse, courseFromDb), Times.Never);
            _courseRepositoryMock.Verify(repo => repo.UpdateAsync(courseFromDb!), Times.Never);
        }

        public static IEnumerable<object[]> NoneExistentCourse = new List<object[]>
        {
            new object[]{null},
            new object[]{ new Course {Id = 9999, Name = "None Existent Course", StartDate = DateTime.Now, Status = Status.Deleted}}
        };

        [Fact]
        public async Task Delete_WithValidCourseId_ReturnCreatedCourseViewModel()
        {
            // Arrange
            var inputCourseId = 9999;

            var expectedCourse = new Course
            {
                Id = inputCourseId,
                Name = "Delete Course",
                StartDate = DateTime.Now,
                Status = Status.NotStarted,
            };

            var expectedCourseViewModel = new CourseViewModel
            {
                CourseId = inputCourseId,
                CourseName = "Delete Course",
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetByIdAsync(inputCourseId)).ReturnsAsync(expectedCourse);
            _courseRepositoryMock.Setup(repo => repo.DeleteAsync(inputCourseId)).ReturnsAsync(inputCourseId);
            _mapperMock.Setup(mapper => mapper.Map<CourseViewModel>(expectedCourse)).Returns(expectedCourseViewModel);

            // Act
            var result = await _courseService.Delete(inputCourseId);

            // Assert
            Assert.Equal(result.CourseId, inputCourseId);
            _mapperMock.Verify(mapper => mapper.Map<CourseViewModel>(expectedCourse));
            _courseRepositoryMock.Verify(repo => repo.DeleteAsync(inputCourseId));
        }

        [Theory]
        [MemberData(nameof(NoneExistentCourse))]
        public async Task Delete_WithNonExistentCourseOrDeletedCourse_ThrowsInvalidOperationException(Course? courseFromDb)
        {
            // Arrange
            var inputCourseId = 9999;

            var expectedCourseViewModel = new CourseViewModel
            {
                CourseId = inputCourseId,
                CourseName = "Update Course",
                StartDate = DateTime.Now,
            };

            _courseRepositoryMock.Setup(repo => repo.GetByIdAsync(inputCourseId)).ReturnsAsync(courseFromDb);
            _mapperMock.Setup(mapper => mapper.Map<CourseViewModel>(courseFromDb)).Returns(expectedCourseViewModel);
            _courseRepositoryMock.Setup(repo => repo.DeleteAsync(inputCourseId)).ReturnsAsync(inputCourseId);

            // Act, Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await _courseService.Delete(inputCourseId));
            _mapperMock.Verify(mapper => mapper.Map<CourseViewModel>(courseFromDb), Times.Never);
            _courseRepositoryMock.Verify(repo => repo.DeleteAsync(inputCourseId), Times.Never);
        }
    }
}