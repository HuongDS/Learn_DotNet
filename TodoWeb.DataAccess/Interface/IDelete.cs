namespace ToDoApp.Domain.Interface
{
    public interface IDelete
    {
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }
    }
}
