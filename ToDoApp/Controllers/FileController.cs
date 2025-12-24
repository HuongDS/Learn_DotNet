using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ToDoApp.Domain.AppsettingsConfigurations;

namespace ToDoApp.Controllers
{
    public class FileController : ControllerBase
    {
        private readonly FileInformation _fileInformation;

        public FileController(IOptions<FileInformation> fileInformation)
        {
            _fileInformation = fileInformation.Value;
        }

        //[HttpGet("{path}/read")]
        //public async Task<ActionResult> ReadFileAsync(string path)
        //{
        //    //var content = await System.IO.File.ReadAllTextAsync(path);

        //    //return Ok(content);

        //    using StreamReader reader = new StreamReader(path);

        //    string line = null;
        //    while ((line = reader.ReadLine()) != null)
        //    {
        //        Console.WriteLine(line);
        //    }

        //    return Ok();
        //}

        [HttpGet("{fileName}/read")]
        public async Task<ActionResult> ReadFileAsync(string fileName)
        {
            var path = Path.Combine(_fileInformation.RootDirectory, fileName);
            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File '{fileName}' not found.");
            }

            using StreamReader reader = new StreamReader(path);

            string line = null;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }

            return Ok();
        }

        //[HttpPost("{path}/write")]
        //public async Task<ActionResult> WriteFileAsync(string path, string content)
        //{
        //    //await System.IO.File.WriteAllTextAsync(path, content);

        //    using var writer = new StreamWriter(path, append: true);

        //    await writer.WriteLineAsync(content);

        //    return Ok();
        //}

        [HttpPost("{path}/write")]
        public async Task<ActionResult> WriteFileAsync(string fileName, string content)
        {
            var path = Path.Combine(_fileInformation.RootDirectory, fileName);
            if (!System.IO.File.Exists(path))
            {
                Directory.CreateDirectory(_fileInformation.RootDirectory);
            }

            using var writer = new StreamWriter(path, append: true);

            await writer.WriteLineAsync(content);

            return Ok();
        }

        [HttpPost("upload")]
        public async Task<ActionResult> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded or file is empty");
            }

            var path = Path.Combine(_fileInformation.RootDirectory, file.FileName);

            using var stream = new FileStream(path, FileMode.Create);
            try
            {
                await file.CopyToAsync(stream);
                return Ok($"File '{file.FileName}' uploaded successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{fileName}/download")]
        public async Task<ActionResult> DownloadFileAsync(string fileName)
        {
            var path = Path.Combine(_fileInformation.RootDirectory, fileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound("File does not exist.");
            }

            try
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(path);
                var contentType = "application/octet-stream";

                Response.Headers["Content-Disposition"] = $"inline; filaname = \"{fileName}\"";

                return File(fileBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}
