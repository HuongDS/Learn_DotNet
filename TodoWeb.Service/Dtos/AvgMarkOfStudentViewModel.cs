namespace ToDoApp.Application.Dtos
{
    public class AvgMarkOfStudentViewModel
    {
        public int StuddentID { get; set; }
        public string StudentName { get; set; }
        public List<Dictionary<string, decimal>> Avg { get; set; }
        public decimal TotalAvg { get; set; }
    }
}
