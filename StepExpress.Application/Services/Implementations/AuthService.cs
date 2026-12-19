using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AuthService(UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }



        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password)
        {
            var existingUser = await _userManager.FindByEmailAsync(user.Email);

            if(existingUser != null)
            {
                throw new Exception("User with this email already exists!");
            }

            if(user == null)
            {
                throw new ArgumentNullException("User cannot be null!");
            }

            var newUser = _mapper.Map<ApplicationUser>(user);

            var result = await _userManager.CreateAsync(newUser, password);
            return result;
        }



        public async Task<bool> LoginUser(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                throw new Exception("User not found!");
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.PasswordHash);
            if (!isPasswordValid)
            {
                throw new Exception("Invalid password!");
            }
            return true;
        }







    }
}
