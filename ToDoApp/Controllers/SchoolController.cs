using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using ToDoApp.Application.ActionFilters;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    //[TypeFilter(typeof(AuthorizationFilter), Arguments = ["Admin, User"])]
    //[Authorize(Roles = "Admin, Student")]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _schoolService;

        public SchoolController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        [HttpGet("{id}")]
        //[TypeFilter(typeof(AuthorizationFilter), Arguments = ["Admin"])]

        public IEnumerable<SchoolViewModel> Get(int? id)
        {
            //var userId = HttpContext.Session.GetInt32("UserId");
            //var role = HttpContext.Session.GetString("Role");

            //if (userId == null || role != "Admin")
            //{
            //    return null;
            //}

            return _schoolService.Get(id);
        }

        [HttpGet("{id}/details")]
        public SchoolStudentViewModel GetSchoolDetails(int id)
        {
            return _schoolService.GetSchoolDetail(id);
        }

        [HttpPost]
        public SchoolViewModel Post(SchoolCreateModel data)
        {
            return _schoolService.Post(data);
        }

        [HttpPut]
        public SchoolViewModel Put(SchoolUpdateModel data)
        {
            return _schoolService.Put(data);
        }

        [HttpDelete]
        public SchoolViewModel Delete(int SId)
        {
            return _schoolService.Delete(SId);
        }

        [HttpGet("key")]
        public List<SchoolViewModel> GetSchoolsByKey(string key)
        {
            return _schoolService.GetSchoolsByKey(key);
        }

        [HttpGet("{sortBy}/{pageIndex}/{pageSize}")]
        public List<SchoolViewModel> GetSchoolsWithPagination(string sortBy, int pageIndex, int pageSize)
        {
            return _schoolService.GetSchoolsWithPagination(sortBy, pageIndex, pageSize);
        }

        //[HttpGet("excel")]
        //public async Task<IActionResult> ExportSchool()
        //{
        //    var school = _schoolService.GetSchoolsWithPagination("", 1, 100);

        //    using var stream = new MemoryStream();
        //    using var excelFile = new ExcelPackage(stream);

        //    var workSheet = excelFile.Workbook.Worksheets.Add("Schools");
        //    workSheet.Cells[1, 1].LoadFromCollection(school, true, TableStyles.Light1);

        //    await excelFile.SaveAsAsync(stream);

        //    return File(stream.ToArray(), "application/octet-stream", "Schools.xlsx");
        //}

        [HttpPost("excel")]
        public async Task<IActionResult> ImportFile(IFormFile file)
        {
            using var excelFile = new ExcelPackage(file.OpenReadStream());

            var workSheet = excelFile.Workbook.Worksheets.FirstOrDefault();

            if (workSheet == null)
            {
                return BadRequest("No worksheet found in the provide Excel file.");
            }

            var schoolName = workSheet.Cells[1, 2].Text;

            List<SchoolCreateModel> list = new List<SchoolCreateModel>();

            var i = 1;
            while (workSheet.Cells[i, 1].Text.Length != 0)
            {
                SchoolCreateModel newSchool = new SchoolCreateModel
                {
                    Name = workSheet.Cells[i, 1].Text,
                    Address = workSheet.Cells[i, 2].Text,
                };
                list.Add(newSchool);
                i++;
            }

            var size = list.Count;

            foreach (var school in list)
            {
                _schoolService.Post(school);
            }

            return Ok("Done");
        }

        [HttpGet("test-hangfire")]
        public async Task<IActionResult> TestHangfire()
        {
            String jobId = BackgroundJob.Enqueue(() => Console.WriteLine("Hello, Hangfire!"));

            String jobId2 = BackgroundJob.Schedule(() => Console.WriteLine("Hello, Hangfire 02"), TimeSpan.FromSeconds(10));

            BackgroundJob.ContinueJobWith(jobId2, () => Console.WriteLine("continous job"));

            return Ok();
        }
    }
}
