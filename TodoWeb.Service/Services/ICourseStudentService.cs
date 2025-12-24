using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface ICourseStudentService
    {
        public IEnumerable<CourseStudentViewModel> Get(int? id);
        public AllCourseInStudentViewModel AssignStudentToCourse(AssignStudentToCourseModel data);
        public MarkOfCourseStudentViewModel UpdateMark(int cID, int sID, UpdateMarkModel data);
    }

    public class CourseStudentService : ICourseStudentService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CourseStudentService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IEnumerable<CourseStudentViewModel> Get(int? id)
        {
            var query = _context.Course
                .Include(x => x.CourseStudents)
                .ThenInclude(x => x.Student)
                .ThenInclude(x => x.School)
                .AsQueryable();
            if (id.HasValue)
            {
                query = query.Where(x => x.Id == id && x.DeleteAt == DateTime.MinValue);
            }
            return _mapper.ProjectTo<CourseStudentViewModel>(query).ToList();
        }

        public AllCourseInStudentViewModel AssignStudentToCourse(AssignStudentToCourseModel data)
        {
            var course = _context.Course.FirstOrDefault(x => x.Id == data.CourseId && x.DeleteAt == DateTime.MinValue);
            var student = _context.Student.FirstOrDefault(x => x.Id == data.StudentId && x.DeleteAt == DateTime.MinValue);
            if (course != null && student != null)
            {
                var assign = _mapper.Map<CourseStudent>(data);
                _context.CourseStudent.Add(assign);
                _context.SaveChanges();
                var courses = _context.CourseStudent
                                      .Include(x => x.Course)
                                      .Where(x => x.StudentId == data.StudentId)
                                      .ToList();
                return new AllCourseInStudentViewModel
                {
                    SID = data.StudentId,
                    StudentName = student.FirstName + " " + student.LastName,
                    Courses = courses.Select(x => new CourseViewModel
                    {
                        CourseId = data.CourseId,
                        CourseName = x.Course.Name,
                        StartDate = x.Course.StartDate,
                    }).ToList(),
                };
            }
            return null;
        }

        public MarkOfCourseStudentViewModel UpdateMark(int cID, int sID, UpdateMarkModel data)
        {
            var courseStudent = _context.CourseStudent
                             .FirstOrDefault(x => x.CourseId == cID && x.StudentId == sID);
            if (courseStudent != null)
            {
                courseStudent.Assignment = data.Assign != courseStudent.Assignment ? data.Assign : courseStudent.Assignment;
                courseStudent.Practical = data.Practical != courseStudent.Practical ? data.Practical : courseStudent.Practical;
                courseStudent.Final = data.Final != courseStudent.Final ? data.Final : courseStudent.Final;
                _context.SaveChanges();
                var couInfo = _context.Course.FirstOrDefault(x => x.Id == cID);
                var stuInfo = _context.Student.FirstOrDefault(x => x.Id == sID);
                return new MarkOfCourseStudentViewModel
                {
                    CourseID = cID,
                    CourseName = couInfo.Name,
                    StuID = sID,
                    StuName = stuInfo.FirstName + " " + stuInfo.LastName,
                    Assign = courseStudent.Assignment,
                    Final = courseStudent.Final,
                    Practical = courseStudent.Practical,
                };
            }
            return null;
        }


    }
}
