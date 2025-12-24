using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Paging;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface ISchoolService
    {
        public IEnumerable<SchoolViewModel> Get(int? SId);
        public SchoolStudentViewModel GetSchoolDetail(int schoolId);
        SchoolViewModel Post(SchoolCreateModel data);
        SchoolViewModel Put(SchoolUpdateModel data);
        SchoolViewModel Delete(int SId);
        public List<SchoolViewModel> GetSchoolsByKey(string key);
        public List<SchoolViewModel> GetSchoolsWithPagination(string sortBy, int pageIndex, int pageSize);

    }

    public class SchoolService : Pagination, ISchoolService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public SchoolService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IEnumerable<SchoolViewModel> Get(int? SId)
        {
            var query = _context.School.Where(x => x.DeleteAt == DateTime.MinValue).AsQueryable();
            if (SId.HasValue)
            {
                query = query.Where(x => x.Id == SId);
            }
            return _mapper.ProjectTo<SchoolViewModel>(query).ToList();
        }

        public SchoolViewModel Post(SchoolCreateModel data)
        {
            var checkName = _context.School.Any(x => x.Name.ToLower().Equals(data.Name.ToLower()) && x.DeleteAt == DateTime.MinValue);
            if (checkName) return null;
            var newSchool = new School
            {
                Name = data.Name,
                Address = data.Address,
            };

            var state = _context.Entry(newSchool).State;

            _context.School.Add(newSchool);
            //_context.Entry(newSchool).State = EntityState.Added;

            state = _context.Entry(newSchool).State;

            _context.SaveChanges();

            //state = _context.Entry(newSchool).State;

            //data.Address = "123";

            //state = _context.Entry(newSchool).State;

            //_context.SaveChanges();

            return _mapper.Map<SchoolViewModel>(newSchool);
        }

        public SchoolViewModel Put(SchoolUpdateModel data)
        {
            var school = _context.School.FirstOrDefault(x => x.Id == data.Id && x.DeleteAt == DateTime.MinValue);
            if (school == null) return null;
            school.Name = data.Name.Length != 0 ? data.Name : school.Name;
            school.Address = data.Address.Length != 0 ? data.Address : school.Address;
            _context.School.Update(school);
            _context.SaveChanges();
            return _mapper.Map<SchoolViewModel>(school);
        }

        public SchoolViewModel Delete(int SId)
        {
            var school = _context.School.FirstOrDefault(x => x.Id == SId && x.DeleteAt == DateTime.MinValue);
            if (school == null) return null;
            _context.School.Remove(school);
            _context.SaveChanges();
            return _mapper.Map<SchoolViewModel>(school);
        }

        public SchoolStudentViewModel GetSchoolDetail(int schoolId)
        {
            var school = _context.School.FirstOrDefault(x => x.Id == schoolId && x.DeleteAt == DateTime.MinValue);
            if (school == null || school.DeleteAt != DateTime.MinValue) return new SchoolStudentViewModel();

            _context.Entry(school).Collection(x => x.Students).Load();
            var students = school.Students.Where(x => x.DeleteAt == DateTime.MinValue);

            return _mapper.Map<SchoolStudentViewModel>(school);
        }

        public List<SchoolViewModel> GetSchoolsByKey(string key)
        {
            return _context.School.Where(x => x.Name.Contains(key)).Select(x => _mapper.Map<SchoolViewModel>(x)).ToList();
        }

        public List<SchoolViewModel> GetSchoolsWithPagination(string sortBy, int pageIndex, int pageSize)
        {
            var (skip, take) = GetWithPagination(pageIndex, pageSize);
            var query = _context.School.Skip(skip).Take(take);
            if (sortBy.ToLower() == "address")
            {
                query = query.OrderBy(x => x.Address);
            }
            else
            {
                query = query.OrderBy(x => x.Name);
            }
            return query.Select(x => _mapper.Map<SchoolViewModel>(x)).ToList();
        }
    }
}

