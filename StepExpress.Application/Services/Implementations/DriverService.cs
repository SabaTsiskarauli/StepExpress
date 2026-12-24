using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementations
{
    public class DriverService : IDriverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDriverRepository _driverRepository;
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;



        public DriverService(IUnitOfWork unitOfWork, IMapper mapper, IDriverRepository driverRepository, IAuthService authService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _driverRepository = driverRepository;
            _authService = authService;
            _userManager = userManager;

        }


       public async Task<ICollection<DriverDTO>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllDriversAsync();
            return _mapper.Map<ICollection<DriverDTO>>(drivers);
        }

        public async Task<DriverDTO> GetDriverByIdAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            return _mapper.Map<DriverDTO>(driver);
        }

        public async Task CreateDriverAsync(CreateDriverDTO createDriverDTO)
        {
            var driver = _mapper.Map<Driver>(createDriverDTO);
            await _driverRepository.CreateDriverAsync(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            if (driver == null)
            {
                throw new Exception("Driver not found");
            }
            _mapper.Map(updateDriverDTO, driver);
            _driverRepository.UpdateDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }


        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            if (driver == null)
            {
                throw new Exception("Driver not found");
            }
            _driverRepository.DeleteDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<DriverDTO> GetDriverByUserIdAsync(int userId)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(userId);
            return _mapper.Map<DriverDTO>(driver);
        }



        public async Task<bool> LinkUserToDriver(int driverId, string email)
        {
            var userEmailDto = new UserEmailDTO { Email = email };
            var user = await _authService.GetUserByEmail(userEmailDto);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            var result = await _driverRepository.LinkUserToDriverAsync(driverId, user.Id);
            var createRole = await _userManager.AddToRoleAsync(user, "Driver");
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }





    }
}
