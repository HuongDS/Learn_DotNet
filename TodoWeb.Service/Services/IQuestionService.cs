using AutoMapper;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Paging;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface IQuestionService
    {
        public IEnumerable<QuestionViewModel> GetQuestions(int? id);
        public QuestionViewModel Post(QuestionCreateModel data);
        public QuestionViewModel Update(QuestionUpdateModel data);
        public QuestionViewModel Delete(int id);
        public List<QuestionViewModel> GetQuestionsByKey(string key);
        public List<QuestionViewModel> GetQuestionWithPagination(int pageIndex, int pageSize);
    }

    public class QuestionService : Pagination, IQuestionService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public QuestionService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IEnumerable<QuestionViewModel> GetQuestions(int? id)
        {
            var query = _context.Questions.Where(x => x.DeleteAt == DateTime.MinValue).AsQueryable();
            if (id.HasValue)
            {
                query = query.Where(x => x.Id == id);
            }
            return _mapper.ProjectTo<QuestionViewModel>(query).ToList();
        }

        public QuestionViewModel Post(QuestionCreateModel data)
        {
            var newQuestion = _mapper.Map<Questions>(data);
            _context.Questions.Add(newQuestion);
            _context.SaveChanges();
            return _mapper.Map<QuestionViewModel>(newQuestion);
        }

        public QuestionViewModel Update(QuestionUpdateModel data)
        {
            var question = _context.Questions.FirstOrDefault(x => x.Id == data.Id && x.DeleteAt == DateTime.MinValue);
            if (question != null)
            {
                _mapper.Map(data, question);
                _context.Questions.Update(question);
                _context.SaveChanges();
                return _mapper.Map<QuestionViewModel>(question);
            }
            return null;
        }

        public QuestionViewModel Delete(int id)
        {
            var question = _context.Questions.FirstOrDefault(x => x.Id == id && x.DeleteAt == DateTime.MinValue);
            if (question != null)
            {
                _context.Questions.Remove(question);
                _context.SaveChanges();
                return _mapper.Map<QuestionViewModel>(question);
            }
            return null;
        }

        public List<QuestionViewModel> GetQuestionsByKey(string key)
        {
            return _context.Questions.Where(x => x.Question.Contains(key)).Select(x => _mapper.Map<QuestionViewModel>(x)).ToList();
        }

        public List<QuestionViewModel> GetQuestionWithPagination(int pageIndex, int pageSize)
        {
            var (skip, take) = GetWithPagination(pageIndex, pageSize);
            return _context.Questions.Skip(skip).Take(take).OrderBy(x => x.Question).Select(x => _mapper.Map<QuestionViewModel>(x)).ToList();
        }
    }
}
