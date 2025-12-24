using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface ISubmitService
    {
        public ViewScore Submit(TestSubmitModel data);
    }

    public class SubmitService : ISubmitService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public SubmitService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public ViewScore Submit(TestSubmitModel data)
        {
            var checkDup = _context.SubmitTest.Any(x => x.TestId == data.TestId && x.StudentId == data.StudentId);
            if (checkDup) return null;
            var test = _context.Test
                                .Include(x => x.QuestionsTest)
                                .ThenInclude(x => x.Questions)
                                .Include(x => x.Course)
                                .ThenInclude(x => x.CourseStudents)
                                .FirstOrDefault(x => x.Id == data.TestId);
            var newSubmit = _mapper.Map<SubmitTest>(data);
            newSubmit.Test = test;
            var answers = test.QuestionsTest.ToDictionary(x => x.QuestionId, x => x.Questions.Answer);
            newSubmit.NumberOfCorrectAnswer = data.Answers.Count(x => answers.ContainsKey(x.Key) && answers.ContainsValue(x.Value));
            decimal score = (10 * (decimal)newSubmit.NumberOfCorrectAnswer / answers.Count);
            var courseStudent = test.Course.CourseStudents.FirstOrDefault(x => x.StudentId == data.StudentId);
            if (courseStudent != null)
            {
                courseStudent.Final = score;
            }
            _context.SubmitTest.Add(newSubmit);
            _context.SaveChanges();
            return new ViewScore
            {
                Score = score,
                NumberOfCorrectAnswer = newSubmit.NumberOfCorrectAnswer,
                CourseId = test.Course.Id,
                CourseName = test.Course.Name,
            };
        }
    }
}
