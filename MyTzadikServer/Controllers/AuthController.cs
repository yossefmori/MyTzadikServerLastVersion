using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MyTzadikDAL;
using MyTzadikDAL.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        public IAuthRepository authRepository;
        private readonly IConfiguration _config;

        public AuthController(IAuthRepository authRepository, ILogger<AuthController> logger, IConfiguration config)
        {
            this.authRepository = authRepository;
            _logger = logger;
            _config = config;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginModel loginModel)
        {
            try
            {
                var result = await authRepository.Login(loginModel);

                //return Ok(result);
               
                if (result != null)
                {
                    var token = GenerateJwtToken(result);
                    return Ok(new { token });
                }
                return Unauthorized();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<ActionResult> Register(RegisterModel registerModel)
        {
            try
            {
                var result = await authRepository.Register(registerModel);

                if(result?.Error != null && result.Error.Count > 0)
                {
                    return BadRequest(result.Error);
                }

                if (result != null)
                {
                    var token = GenerateJwtToken(result);
                    return Ok(new { token });
                }

                return Unauthorized();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        private string GenerateJwtToken(UserModel login)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("UserId", $"{login.UserId}"),                
                new Claim("Role", $"{login.UserRoleId}"),
                new Claim("UserName", $"{login.UserName}"),
                //new Claim(JwtRegisteredClaimNames.Sub, username),
                //new Claim(JwtRegisteredClaimNames., $"{userId}"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
