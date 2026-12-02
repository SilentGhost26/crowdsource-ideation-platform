using System.Net.NetworkInformation;
using API.Application.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Controllers
{
    [Route("api/test")]
    [ApiController]
    [Authorize]
    public class Example : ControllerBase
    {
        private readonly ICurrentUserService _currentUserService;

        public Example (ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { mensaje = $"The API is OK", ID = $"{_currentUserService.UserId}", Rol = _currentUserService.Role?.ToList() });
        }
    }
}
