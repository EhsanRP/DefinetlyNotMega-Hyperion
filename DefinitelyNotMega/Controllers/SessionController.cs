using DefinitelyNotMega.DTOs;
using DefinitelyNotMega.DTOs.Files;
using DefinitelyNotMega.Services;
using DefinitelyNotMega.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;

namespace DefinitelyNotMega.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController(ISessionService sessionService,IFileStorageService fileStorageService) : BaseApiController
    {
        [HttpGet]
        public List<FileInfo[]> InitSession()
        {
            return fileStorageService.LoadFiles("H:\\Movies");
        }
    }
}