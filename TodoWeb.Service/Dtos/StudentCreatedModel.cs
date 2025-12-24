using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Application.Dtos
{
    public class StudentCreatedModel
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public decimal Balance { get; set; }
        public int SId { get; set; }
        public List<string> Emails { get; set; } = new List<string>();
        public Address Address { get; set; }
    }

    public class Address
    {
        public string Street { get; set; }
        public string ZipCode { get; set; }
    }
}
