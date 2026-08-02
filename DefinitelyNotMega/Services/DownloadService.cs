using DefinitelyNotMega.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DefinitelyNotMega.Services;

public class DownloadService(HyperionDbContext context,ILogger<DownloadService> logger) : IDownloadService
{
    public async Task<FileStreamResult> DownloadFile()
    {
        var file = await context.FilesEntity.FirstOrDefaultAsync(x=> x.Id == 5);
        if (file is null)
        {
            logger.LogInformation("File not found");
        }
        var stream = File.OpenRead(file!.FilePath);
        return new FileStreamResult(stream, "application/octet-stream")
        {
            FileDownloadName = file.FileName
        };
    }
}