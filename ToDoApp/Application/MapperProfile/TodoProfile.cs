using AutoMapper;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.MapperProfile
{
    public class TodoProfile : Profile
    {
        public TodoProfile()
        {
            // Map Course to CourseViewModel
            CreateMap<Course, CourseViewModel>()
                    .ForMember(dest => dest.CourseId, x => x.MapFrom(src => src.Id))
                    .ForMember(dest => dest.CourseName, x => x.MapFrom(src => src.Name))
                    .ReverseMap();

            CreateMap<CourseCreateModel, Course>();

            CreateMap<CourseUpdateModel, Course>()
                    .ForMember(dest => dest.Name, config =>
                    {
                        config.PreCondition(src => !string.IsNullOrEmpty(src.Name));
                        config.MapFrom(src => src.Name);
                    })
                    .ForMember(dest => dest.StartDate, config =>
                    {
                        config.PreCondition(src => src.StartDate != null);
                        config.MapFrom(src => src.StartDate);
                    });

            CreateMap<CourseStudent, MarkOfCourseViewModel>()
                .ForMember(dest => dest.CourseID, config => config.MapFrom(src => src.CourseId))
                .ForMember(dest => dest.CourseName, config => config.MapFrom(src => src.Course.Name))
                .ForMember(dest => dest.Marks, config =>
                {
                    config.MapFrom(src => new Dictionary<string, decimal>
                    {
                        { "Assignment", src.Assignment},
                        { "Practical", src.Practical},
                        { "Final", src.Final}
                    });
                });

            CreateMap<Course, CourseStudentViewModel>()
                .ForMember(dest => dest.CourseId, config => config.MapFrom(src => src.Id))
                .ForMember(dest => dest.Student, config => config.MapFrom(src =>
                            src.CourseStudents.Select(x => x.Student)));

            CreateMap<AssignStudentToCourseModel, CourseStudent>();

            CreateMap<Student, StudentViewModel>()
                    .ForMember(dest => dest.FullName, config => config.MapFrom(src => src.FirstName + " " + src.LastName))
                    .ForMember(dest => dest.SchoolName, config => config.MapFrom(x => x.School.Name));


            CreateMap<Student, StudentCourseViewModel>()
                .ForMember(dest => dest.StudentId, config => config.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentName, config => config.MapFrom(src => src.FirstName + " " + src.LastName))
                .ForMember(dest => dest.Courses, config => config.MapFrom(src => src.CourseStudents.Select(x => x.Course).ToList()));

            CreateMap<Student, StudentDetailsViewModel>()
                .ForMember(dest => dest.StudentId, config => config.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentName, config => config.MapFrom(src => src.FirstName + " " + src.LastName))
                .ForMember(dest => dest.School, config => config.MapFrom(src => src.School))
                .ForMember(dest => dest.Courses, config => config.MapFrom(src => src.CourseStudents.ToList()));

            CreateMap<StudentCreatedModel, Student>();

            CreateMap<School, SchoolViewModel>();

            CreateMap<School, SchoolStudentViewModel>()
                .ForMember(dest => dest.Students, config => config.MapFrom(src => src.Students.Where(x => x.DeleteAt == DateTime.MinValue).ToList()));

            CreateMap<Questions, QuestionViewModel>();

            CreateMap<QuestionCreateModel, Questions>();

            CreateMap<QuestionUpdateModel, Questions>()
                .ForMember(dest => dest.Question, config =>
                {
                    config.PreCondition(src => src.Question.Length > 0);
                    config.MapFrom(src => src.Question);
                })
                .ForMember(dest => dest.Answer, config =>
                 {
                     config.PreCondition(src => src.Answer.Length == 1);
                     config.MapFrom(src => src.Answer);
                 });

            CreateMap<QuestionsTest, Questions>()
                .ForMember(dest => dest.Id, config => config.MapFrom(src => src.QuestionId))
                .ForMember(dest => dest.Question, config => config.MapFrom(src => src.Questions.ToString()));

            CreateMap<Test, TestViewModel>();


            CreateMap<Test, FullTestViewModel>()
                .ForMember(dest => dest.CourseId, config => config.MapFrom(src => src.Course.Id))
                .ForMember(dest => dest.Questions, config => config.MapFrom(src => src.QuestionsTest
                                                                                      .Select(x => x.Questions).ToList()));

            CreateMap<TestSubmitModel, SubmitTest>();


        }
    }
}
