namespace CineMixBooking.Services.Interfaces;

public interface IFileService
{
    Task<string> UploadImageAsync(IFormFile file, string folderName, CancellationToken ct = default);
    void DeleteImage(string? fileName, string folderName);
}