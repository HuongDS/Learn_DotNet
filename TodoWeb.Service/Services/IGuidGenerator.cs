namespace ToDoApp.Application.Services
{
    public interface IGuidGenarator
    {
        Guid Genarate();
    }

    public class GuidGenarator : IGuidGenarator
    {
        Guid guid;
        public GuidGenarator()
        {
            guid = Guid.NewGuid();
        }

        public Guid Genarate()
        {
            return guid;
        }
    }
}
