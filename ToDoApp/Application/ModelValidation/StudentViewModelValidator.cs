using FluentValidation;
using ToDoApp.Application.Dtos;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.ModelValidation
{
    public class StudentViewModelValidator : AbstractValidator<StudentCreatedModel>
    {
        private readonly IApplicationDbContext _dbContext;

        public StudentViewModelValidator(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("Name is required.")
                .Must(DoesNotExist)
                .WithMessage("First Name cannot be duplicated!");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Name is required.");

            RuleForEach(x => x.Emails)
                .EmailAddress()
                .WithMessage("Invalid Email Format!");

            RuleFor(x => x.Address)
                .SetValidator(new AddressValidator())
                .WithMessage("Invalid address format.");
        }


        private bool DoesNotExist(string firstName)
        {
            return !_dbContext.Student.Any(x => x.FirstName == firstName);
        }

    }
}
