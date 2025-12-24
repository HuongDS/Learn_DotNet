using FluentValidation;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.ModelValidation
{
    public class UserValidator : AbstractValidator<CreateUser>
    {
        private readonly IApplicationDbContext _context;
        public UserValidator(IApplicationDbContext context)
        {
            _context = context;

            RuleFor(x => x.EmailAddress)
                .EmailAddress()
                .WithMessage("Invalid email format.")
                .Must(IsNotDup)
                .WithMessage("Email can not be duplicated!");

            RuleFor(x => x.PassWord)
                .NotEmpty()
                .Length(3, 20)
                .WithMessage("Password must be from 3 to 20.");

            RuleFor(x => x.FullName)
                .NotEmpty();

            RuleFor(x => x.Role)
                .IsInEnum()
                .WithMessage("Enum is not valid.");

        }

        private bool IsNotDup(string email)
        {
            return !_context.Users.Any(u => u.EmailAddress == email);
        }
    }
}
