using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RoleDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StepExpress.Application.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;


        public AuthService(UserManager<ApplicationUser> userManager, IMapper mapper, IConfiguration configuration)
        {
            _userManager = userManager;
            _mapper = mapper;
            _configuration = configuration;
        }



        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password)
        {
            if(user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null!");
            }

            var existingUser = await _userManager.FindByEmailAsync(user.Email);

            if(existingUser != null)
            {
                throw new Exception("User with this email already exists!");
            }

            var result = await _userManager.CreateAsync(user, password);
            return result;
        }



        public async Task<ApplicationUser> GetUserByEmail(UserEmailDTO dto)
        {
            return await _userManager.FindByEmailAsync(dto.Email);
            
        }





        public async Task<AuthResponseDTO> LoginUser(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            AuthResponseDTO authResponse = new AuthResponseDTO();
            if (user == null)
            {
                authResponse.Message = "User not found!";
                return authResponse;
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.PasswordHash);
            if (!isPasswordValid)
            {
                    authResponse.Message = "Invalid password!";
                    return authResponse;
            }
            var response = await GenerateJwtToken(user);
            await _userManager.UpdateAsync(user); // Update the user with the new refresh token and expiry time

            return response;
        }



        public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDto)
        {
            AuthResponseDTO authResponse = new AuthResponseDTO();
            if(refreshTokenDto == null || string.IsNullOrEmpty(refreshTokenDto.RefreshToken))
            {
                authResponse.Message = "Refresh token is required!";
                return authResponse;
            }
            var user = await _userManager.Users.FirstOrDefaultAsync<ApplicationUser>(u => u.RefreshToken == refreshTokenDto.RefreshToken);

            if(user == null)
            {
                authResponse.Message = "Invalid refresh token!";
                return authResponse;
            }

            if (user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                authResponse.Message = "Refresh token has expired!";
                return authResponse;
            }

            if(user.RefreshTokenExpiryTime < DateTime.UtcNow - TimeSpan.FromMinutes(60))
            {
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                await _userManager.UpdateAsync(user);
            }

            var responce = await GenerateJwtToken(user);
            await _userManager.UpdateAsync(user); // Update the user with the new refresh token and expiry time
            return responce;


        }





        private async Task<AuthResponseDTO> GenerateJwtToken(ApplicationUser user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expireMinutes = int.Parse(_configuration["Jwt:ExpirationInMinutes"]);
            var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName)
        };


            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            var refreshToken = Guid.NewGuid().ToString();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // Set refresh token expiry time to 7 days

            return new AuthResponseDTO
            {
                Token = tokenString,
                ExpiresAt = expiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExpiryTime = user.RefreshTokenExpiryTime ?? DateTime.UtcNow.AddDays(7),
            };
        }


        public async Task CreateSuperAdminAsync(SuperAdminDTO superAdminDto)
        {
            var secretKey = _configuration["SuperAdmin:SecretKey"];
            if(string.IsNullOrWhiteSpace(secretKey) || superAdminDto.Secret != secretKey)
            {
                throw new UnauthorizedAccessException("Invalid secret key for creating super admin.");
            }
            var superAdmin = await _userManager.GetUsersInRoleAsync("SuperAdmin");
            if(superAdmin.Any())
            {
                throw new InvalidOperationException("Super admin already exists.");
            }

            var existingUser = await _userManager.FindByEmailAsync(superAdminDto.Email);

            if (existingUser != null)
            {
                throw new Exception("User with this email already exists!");
            }


            //email check

            var user = new ApplicationUser
        {
            UserName = superAdminDto.Email,
            Email = superAdminDto.Email
        };

            var createUser = await _userManager.CreateAsync(user, superAdminDto.Password);

            if(!createUser.Succeeded)
            {
                await _userManager.DeleteAsync(user); // Rollback user creation if role assignment fails
                throw new Exception("Failed to create super admin user or assign role.");
            }


            var createRole = await _userManager.AddToRoleAsync(user, "SuperAdmin");

            if(!createUser.Succeeded)
            {
                await _userManager.DeleteAsync(user); // Rollback user creation if role assignment fails
                throw new Exception("Failed to create super admin user or assign role.");
            }

            




        }


        

        
    }
}
