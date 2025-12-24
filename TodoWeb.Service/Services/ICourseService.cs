using System.Reflection.Metadata;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Paging;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;
using TodoWeb.DataAccess.Repositories;

namespace ToDoApp.Application.Services
{

    public interface ICourseService
    {
        public Task<IEnumerable<CourseViewModel>> Get(int? id);
        public Task<CourseViewModel> Post(CourseCreateModel data);
        public Task<CourseViewModel> Update(CourseUpdateModel data);
        public Task<CourseViewModel> Delete(int id);

    }

    public class CourseService : Pagination, ICourseService
    {
        private readonly IMapper _mapper;
        private readonly ICourseRepository _courseRepository;

        public CourseService(IMapper mapper, ICourseRepository courseRepository)
        {
            _mapper = mapper;
            _courseRepository = courseRepository;
        }

        public async Task<IEnumerable<CourseViewModel>> Get(int? id)
        {
            var courses = await _courseRepository.GetAllAsync((int)id);

            return _mapper.Map<List<CourseViewModel>>(courses);
        }

        public async Task<CourseViewModel> Post(CourseCreateModel data)
        {
            var dupCourseName = await _courseRepository.GetCoursebyName(data.Name);
            if (dupCourseName == null)
            {
                var newCourse = _mapper.Map<Course>(data);
                await _courseRepository.AddAsync(newCourse);
                return _mapper.Map<CourseViewModel>(newCourse);
            }
            else
            {
                throw new InvalidOperationException($"Course with name '{data.Name}' already exists.");
            }
        }

        public async Task<CourseViewModel> Update(CourseUpdateModel data)
        {
            var oldCourse = await _courseRepository.GetByIdAsync(data.Id);
            if (oldCourse == null || oldCourse.DeleteAt != DateTime.MinValue || oldCourse.Status == Status.Deleted)
            {
                throw new InvalidOperationException("Course not found or has been deleted.");

            }
            _mapper.Map(data, oldCourse);
            await _courseRepository.UpdateAsync(oldCourse);
            return _mapper.Map<CourseViewModel>(data);
        }

        public async Task<CourseViewModel> Delete(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null || course.Status == Status.Deleted)
            {
                throw new InvalidOperationException("Course not found or has been deleted.");
            }
            await _courseRepository.DeleteAsync(id);
            return _mapper.Map<CourseViewModel>(course);
        }
    }
}
