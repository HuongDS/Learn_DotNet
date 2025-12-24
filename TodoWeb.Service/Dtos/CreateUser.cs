using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.Dtos
{
    public class CreateUser
    {
        public string EmailAddress { get; set; }

        public string PassWord { get; set; }
        public string FullName { get; set; }
        public Role Role { get; set; }
    }
}
