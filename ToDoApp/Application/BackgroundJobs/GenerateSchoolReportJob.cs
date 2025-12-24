using Microsoft.Extensions.Options;
using ToDoApp.Application.Services;
using ToDoApp.Domain.AppsettingsConfigurations;

namespace ToDoApp.Application.BackgroundJobs
{
    public class GenerateSchoolReportJob
    {
        private readonly ISchoolService _schoolService;
        private readonly FileInformation _fileInformation;
        public GenerateSchoolReportJob(ISchoolService schoolService, IOptions<FileInformation> fileInformation)
        {
            _schoolService = schoolService;
            _fileInformation = fileInformation.Value;
        }
        public async Task ExecuteAsync()
        {

        }
    }
}
