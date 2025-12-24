using System.Linq;
using AutoMapper;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Paging;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface IStudentService
    {
        public AvgMarkOfStudentViewModel GetAvgMarkOfStudent(int id);
        public StudentDetailsViewModel GetFullDetailsOfStudent(int id);
        StudentCourseViewModel GetStudentDetails(int id);
        IEnumerable<StudentViewModel> GetStudents(int? schoolId);
        public IEnumerable<StudentViewModel> GetStudents();
        StudentViewModel Post(StudentCreatedModel data);
        StudentViewModel Update(StudentUpdateModel data);
        Student Delete(int stuId);
        public List<StudentViewModel> GetStudentsByKey(string key);
        public List<StudentViewModel> GetStudentsWithPagination(string sortBy, int pageIndex, int pageSize);
    }
    public class StudentService : Pagination, IStudentService
    {
        private const string STUDENT_KEY = "StudentKey";
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public StudentService(IApplicationDbContext context, IMapper mapper, IMemoryCache cache)
        {
            _context = context;
            _mapper = mapper;
            _cache = cache;
        }

        /*
            IQueryable
         */

        public IEnumerable<StudentViewModel> GetStudents(int? schoolId)
        {

            var query = _context.Student
                .Where(x => x.DeleteAt == DateTime.MinValue)
                .Include(student => student.School)
                .AsQueryable();

            if (schoolId.HasValue)
            {
                query = query.Where(x => x.School.Id == schoolId);
            }

            var result = _mapper.ProjectTo<StudentViewModel>(query).ToList();
            return result;
        }

        public IEnumerable<StudentViewModel> GetStudents()
        {
            //var data = _cache.Get<IEnumerable<StudentViewModel>>(STUDENT_KEY);

            //if (data == null)
            //{
            //    data = GetAllStudents();

            //    var cacheOption = new MemoryCacheEntryOptions()
            //        .SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            //    _cache.Set(STUDENT_KEY, data, cacheOption);
            //}

            //return data;

            var data = _cache.GetOrCreate(STUDENT_KEY, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return GetAllStudents();
            });
            return data;
        }

        private IEnumerable<StudentViewModel> GetAllStudents()
        {
            var query = _context.Student
                .Where(x => x.DeleteAt == DateTime.MinValue)
                .Include(student => student.School)
                .AsQueryable();


            var result = _mapper.ProjectTo<StudentViewModel>(query).ToList();
            return result;
        }

        public StudentViewModel Post(StudentCreatedModel data)
        {
            var idValid = _context.Student.Any(x => x.Id == data.Id && x.DeleteAt == DateTime.MinValue);
            if (idValid) return null;
            var school = _context.School.FirstOrDefault(school => school.Id == data.SId);
            if (school == null) return null;
            var newStudent = _mapper.Map<Student>(data);
            _context.Student.Add(newStudent);
            _context.SaveChanges();
            _cache.Remove(STUDENT_KEY);
            return _mapper.Map<StudentViewModel>(newStudent);
        }

        public StudentViewModel Update(StudentUpdateModel data)
        {
            var student = _context.Student
                .Where(x => x.DeleteAt == DateTime.MinValue)
                .Include(x => x.School)
                .FirstOrDefault(x => x.Id == data.Id);
            if (student == null) return null;
            //if (data.FirstName.Length != 0) student.FirstName = data.FirstName;
            if (!string.IsNullOrEmpty(data.FirstName)) student.FirstName = data.FirstName;
            if (data.LastName.Length != 0) student.LastName = data.LastName;
            if (data.DateOfBirth.HasValue) student.DateOfBirth = data.DateOfBirth.Value;
            if (data.Address1.Length != 0) student.Address1 = data.Address1;
            if (data.Address2.Length != 0) student.Address2 = data.Address2;
            if (data.SId != 0)
            {
                var oldSchool = student.School;
                var newSchool = _context.School.FirstOrDefault(x => x.Id == data.SId);
                if (newSchool != null)
                {
                    student.SId = newSchool.Id;
                }

            }
            student.Balance = data.Balance;
            _context.Student.Update(student);
            _context.SaveChanges();
            return new StudentViewModel
            {
                Id = student.Id,
                FullName = student.FirstName + " " + student.LastName,
                Age = student.Age,
            };
        }

        public Student Delete(int stuId)
        {
            var student = _context.Student
                .Where(x => x.DeleteAt == DateTime.MinValue)
                .FirstOrDefault(x => x.Id == stuId);
            if (student == null) return null;
            _context.Student.Remove(student);
            _context.SaveChanges();
            return student;
        }

        public StudentCourseViewModel GetStudentDetails(int id)
        {
            var student = _context.Student
                .Include(x => x.CourseStudents)
                .ThenInclude(x => x.Course)
                .Where(x => x.Id == id && x.DeleteAt == DateTime.MinValue)
                .FirstOrDefault();
            //var courses = _context.CourseStudent
            //    .Where(x => x.DeleteAt == DateTime.MinValue)
            //    .Include(x => x.Course)
            //    .Where(x => x.StudentId == id).Select(x => new CourseViewModel
            //    {
            //        CourseId = x.CourseId,
            //        CourseName = x.Course.Name,
            //        StartDate = x.Course.StartDate,
            //    }).ToList();

            if (student != null)
            {
                var result = new StudentCourseViewModel();
                return _mapper.Map(student, result);
            }
            return null;
        }
        public StudentDetailsViewModel GetFullDetailsOfStudent(int id)
        {
            var checkID = _context.Student.Any(x => x.Id == id && x.DeleteAt == DateTime.MinValue);
            if (checkID)
            {
                var data = _context.Student
                                    .Include(x => x.CourseStudents)
                                    .ThenInclude(x => x.Course)
                                    .Include(x => x.School)
                                    .Where(x => x.Id == id && x.DeleteAt == DateTime.MinValue
                                                                         && x.School.DeleteAt == DateTime.MinValue)
                                    .FirstOrDefault();

                return _mapper.Map<StudentDetailsViewModel>(data);
            }
            return null;
        }
        public AvgMarkOfStudentViewModel GetAvgMarkOfStudent(int id)
        {
            var checkID = _context.Student.Any(x => x.Id == id && x.DeleteAt == DateTime.MinValue);
            if (checkID)
            {
                var data = _context.Student
                           .Include(x => x.CourseStudents)
                           .ThenInclude(x => x.Course)
                           .FirstOrDefault(x => x.Id == id);
                var avgOfEachCourse = data.CourseStudents
                                        .Select(x => new Dictionary<string, decimal>()
                                        {
                                            { x.Course.Name, (x.Assignment + x.Practical + x.Final) / 3}
                                        }).ToList();
                return new AvgMarkOfStudentViewModel
                {
                    StuddentID = id,
                    StudentName = data.FirstName + " " + data.LastName,
                    Avg = avgOfEachCourse,
                    TotalAvg = avgOfEachCourse.Sum(x => x.Values.Sum()) / avgOfEachCourse.Count(),
                };

            }
            return null;
        }
        public List<StudentViewModel> GetStudentsByKey(string key)
        {
            return _context.Student
                .Where(x => x.FirstName.Contains(key) || x.LastName.Contains(key))
                .Select(x => _mapper.Map<StudentViewModel>(x)).ToList();
        }
        public List<StudentViewModel> GetStudentsWithPagination(string sortBy, int pageIndex, int pageSize)
        {
            var (skip, take) = GetWithPagination(pageIndex, pageSize);
            var query = _context.Student.Skip(skip).Take(take);
            if (sortBy.ToLower() == "firstname")
            {
                query = query.OrderBy(x => x.FirstName);
            }
            else if (sortBy.ToLower() == "lastname")
            {
                query = query.OrderBy(x => x.LastName);
            }
            else if (sortBy.ToLower() == "dateofbirth")
            {
                query = query.OrderBy(x => x.DateOfBirth);
            }
            else if (sortBy.ToLower() == "balance")
            {
                query = query.OrderBy(x => x.Balance);
            }
            else
            {
                query = query.OrderBy(x => x.Id);
            }
            return query.Select(x => _mapper.Map<StudentViewModel>(x)).ToList();
        }
    }

}
