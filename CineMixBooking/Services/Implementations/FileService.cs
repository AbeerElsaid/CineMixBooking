using CineMixBooking.Services.Interfaces;

namespace CineMixBooking.Services.Implementations;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> UploadImageAsync(IFormFile file, string folderName, CancellationToken ct = default)
    {
        // 1. Build target folder path: wwwroot/images/{folderName}
        string uploadsFolder = Path.Combine(_env.WebRootPath, "images", folderName);

        // 2. Create folder if it doesn't exist yet
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        // 3. Generate a unique file name to prevent overwriting
        string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        // 4. Save the file to disk
        using var fileStream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(fileStream, ct);

        return uniqueFileName;
    }

    public void DeleteImage(string? fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return;

        // Ignore external URLs (like TMDB images)
        if (fileName.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;

        string filePath = Path.Combine(_env.WebRootPath, "images", folderName, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}