using Authenticate;
using BSTU.Results.Collection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPA0010_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : ControllerBase
    {
        private readonly IResultsService _resultsService;
        private readonly IAuthenticateService _authService;

        public ResultsController(IResultsService resultsService, IAuthenticateService authService)
        {
            _resultsService = resultsService;
            _authService = authService;
        }

        [HttpPost("SignIn")]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn([FromBody] LoginDto model)
        {
            var result = await _authService.SignInAsync(model.Login, model.Password, true);
            if (result.Succeeded)
                return Ok("Signed in successfully");
            if (result.IsLockedOut)
                return BadRequest("User is locked out");
            return Unauthorized("Invalid login or password");
        }

        [HttpGet("SignOut")]
        [Authorize]
        public async Task<IActionResult> SignOut()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            await _authService.SignOutAsync();

            var token = GenerateRandomToken();

            return Ok(new { Message = "Signed out successfully", Token = token });
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            if (!(User.IsInRole("READER") || User.IsInRole("WRITER")))
                return Forbid();


            var results = _resultsService.GetResults();
            return Ok(results);
        }

        [HttpGet("{key}")]
        [Authorize]
        public IActionResult GetByKey(int key)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            if (!(User.IsInRole("READER") || User.IsInRole("WRITER")))
                return Forbid();

            var result = _resultsService.GetResult(key);
            if (result == null)
                return NotFound($"Result with key {key} not found.");
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "WRITER")]
        public IActionResult Add([FromBody] string? value)
        {

            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            if (!User.IsInRole("WRITER"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(value))
                return BadRequest("Value cannot be empty.");

            _resultsService.AddResult(value);
            return Ok("Result added.");
        }

        [HttpPut("{key}")]
        [Authorize(Roles = "WRITER")]
        public IActionResult Edit(int key, [FromBody] string newValue)
        {

            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            if (!User.IsInRole("WRITER"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(newValue))
                return BadRequest("New value cannot be empty.");
            try
            {
                _resultsService.EditResult(key, newValue);
                return Ok($"Result with key {key} updated.");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(); 
            }
        }

        [HttpDelete("{key}")]
        [Authorize(Roles = "WRITER")]
        public IActionResult Delete(int key)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized();

            if (!User.IsInRole("WRITER"))
                return Forbid();

            try
            {
                _resultsService.RemoveResult(key);
                return Ok($"Result with key {key} deleted.");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        private string GenerateRandomToken()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 128)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
    public class LoginDto
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
