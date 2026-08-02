using DefinitelyNotMega.Services;
using Microsoft.AspNetCore.Mvc;

namespace DefinitelyNotMega.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController(
        ISessionService sessionService,
        IDownloadService downloadService) : BaseApiController
    {
        
        [HttpGet("download")]
        public Task<FileStreamResult> DownloadFile()
        {
            return downloadService.DownloadFile();
        }
    }
}