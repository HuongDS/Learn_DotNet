namespace ToDoApp.Application.Dtos
{
    public class TestSubmitModel
    {
        public int TestId { get; set; }
        public int StudentId { get; set; }
        public DateTime SubmitAt = DateTime.Now;
        public Dictionary<int, string> Answers { get; set; }

    }
}
