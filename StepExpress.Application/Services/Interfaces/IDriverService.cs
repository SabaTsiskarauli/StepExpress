using StepExpress.Domain.Models.DTOs.DriverDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
    public interface IDriverService
    {
        Task<ICollection<DriverDTO>> GetAllDriversAsync();
        Task<DriverDTO> GetDriverByIdAsync(int id);
        Task CreateDriverAsync(CreateDriverDTO driverDTO);
        Task UpdateDriverAsync(int id, UpdateDriverDTO driverDTO);
        Task DeleteDriverAsync(int id);
        Task<DriverDTO> GetDriverByUserIdAsync(int userId);
        Task<bool> LinkUserToDriver(int driverId, string email);
    }
}
