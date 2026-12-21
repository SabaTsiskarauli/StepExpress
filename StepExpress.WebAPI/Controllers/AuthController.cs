using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RoleDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public AuthController(IAuthService authService, IMapper mapper)
        {
            _authService = authService;
            _mapper = mapper;
        }


        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                var user = _mapper.Map<ApplicationUser>(registerDTO);
                var result = await _authService.RegisterUserAsync(user, registerDTO.PasswordHash);
                if (result.Succeeded)
                {
                    return Ok();
                }
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateSuperAdmin(SuperAdminDTO superAdminDTO)
        {
            await _authService.CreateSuperAdminAsync(superAdminDTO);
            return Ok(new { message = "Super Admin created successfully!" });
        }



        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var authResponse = await _authService.LoginUser(loginDTO);
            if (authResponse.Token != null)
            {
                return Ok(authResponse);
            }
            return BadRequest(authResponse.Message);
        }



        [HttpPost]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO refreshTokenDTO)
        {
            var authResponse = await _authService.RefreshTokenAsync(refreshTokenDTO);
            if (authResponse.Token != null)
            {
                return Ok(authResponse);
            }
            return BadRequest(authResponse.Message);
        }





    }
}
