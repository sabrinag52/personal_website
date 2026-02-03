using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

public class DownloadsController : Controller
{
    private readonly IWebHostEnvironment _env;
    private readonly FileExtensionContentTypeProvider _types = new();

    public DownloadsController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("/downloads/file")]
    public IActionResult FileDownload(string path, string name)
    {
        if (string.IsNullOrWhiteSpace(path) || path.Contains(".."))
            return BadRequest();

        var full = Path.Combine(_env.ContentRootPath, "App_Data", "Downloads", path);

        if (!System.IO.File.Exists(full))
            return NotFound();

        if (!_types.TryGetContentType(full, out var contentType))
            contentType = "application/octet-stream";

        var downloadName = string.IsNullOrWhiteSpace(name) ? Path.GetFileName(full) : name;
        return PhysicalFile(full, contentType, downloadName);
    }
}
