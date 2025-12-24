using Microsoft.Extensions.DependencyInjection;

namespace ToDoApp.Application.Services
{
    public interface ISingletonGenerator
    {
        Guid Generate();
    }

    public class SingletonGenerator : ISingletonGenerator
    {
        private readonly IServiceProvider _serviceProvider;
        public SingletonGenerator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public Guid Generate()
        {
            var guidGenarator = _serviceProvider.GetService<IGuidGenarator>();
            return guidGenarator.Genarate();
        }
    }
}