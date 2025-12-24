using ToDoApp.Application.Services;

namespace ToDoApp.Application.Dtos
{
    public class GuidData
    {
        public IGuidGenarator guidGenarator { get; set; }
        public Guid GetGuid()
        {
            return guidGenarator.Genarate();
        }
    }
}
