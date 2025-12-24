namespace ToDoApp.Application.Dtos
{
    public class StudentUpdateModel
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public int? SId { get; set; }
        public decimal Balance { get; set; }
    }
}
