using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface ITestService
    {
        public TestViewModel CreateNewTest(CreateTestModel data);
        public FullTestViewModel UpdateTest(UpdateTestModel data);
        public FullTestViewModel ViewFullTest(int CourseId);
        public FullTestViewModel ViewFullTest2(int TestId);
    }

    public class TestService : ITestService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TestService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public FullTestViewModel ViewFullTest(int CourseId)
        {
            var test = _context.Test
                                .Include(x => x.QuestionsTest)
                                .ThenInclude(x => x.Questions)
                                .FirstOrDefault(x => x.Course.Id == CourseId && x.DeleteAt == DateTime.MinValue);
            return _mapper.Map<FullTestViewModel>(test);
        }

        public FullTestViewModel ViewFullTest2(int TestId)
        {
            var test = _context.Test
                                .Include(x => x.QuestionsTest)
                                .ThenInclude(x => x.Questions)
                                .FirstOrDefault(x => x.Id == TestId && x.DeleteAt == DateTime.MinValue);
            return _mapper.Map<FullTestViewModel>(test);
        }

        public TestViewModel CreateNewTest(CreateTestModel data)
        {
            var course = _context.Course.FirstOrDefault(x => x.DeleteAt == DateTime.MinValue && x.Id == data.CourseID);
            if (course == null) return null;
            var newTest = new Test()
            {
                Course = course,
            };
            _context.Test.Add(newTest);
            _context.SaveChanges();
            return _mapper.Map<TestViewModel>(newTest);
        }

        public FullTestViewModel UpdateTest(UpdateTestModel data)
        {
            var test = _context.Test
                        .Include(x => x.QuestionsTest)
                        .Include(x => x.Course)
                        .FirstOrDefault(x => x.Id == data.Id && x.DeleteAt == DateTime.MinValue);
            if (test == null) return null;
            var questions = _context.Questions
                            .Include(x => x.QuestionsTest)
                            .Where(x => x.DeleteAt == DateTime.MinValue && data.Questions.Contains(x.Id))
                            .AsQueryable();
            if (data.CourseId != 0)
            {
                var tmpCourse = _context.Course
                        .FirstOrDefault(x => x.DeleteAt == DateTime.MinValue && x.Id == data.CourseId);
                if (tmpCourse != null)
                {
                    test.Course = tmpCourse;
                }
            }
            test.QuestionsTest = questions.Select(x => new QuestionsTest
            {
                Questions = x,
                Test = test,
            }).ToList();
            _context.Test.Update(test);
            _context.SaveChanges();
            return _mapper.Map<FullTestViewModel>(test);
        }


    }
}
