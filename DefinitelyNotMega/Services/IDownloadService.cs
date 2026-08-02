using Microsoft.AspNetCore.Mvc;

namespace DefinitelyNotMega.Services;

public interface IDownloadService
{
    Task<FileStreamResult> DownloadFile();
}