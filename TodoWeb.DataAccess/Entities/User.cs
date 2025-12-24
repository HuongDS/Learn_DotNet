namespace ToDoApp.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string EmailAddress { get; set; }

        public string PassWord { get; set; }
        public string FullName { get; set; }

        public string Salting { get; set; }
        public Role Role { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }

    public enum Role
    {
        Admin,
        Teacher,
        Student
    }
}
