using StepExpress.Domain.Models.DTOs.TruckDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
    public interface ITruckService
    {
        Task<ICollection<TruckDTO>> GetAllTrucksAsync();
        Task<TruckDTO> GetTruckByIdAsync(int id);
        Task CreateTruckAsync(CreateTruckDTO truckDTO);
        Task UpdateTruckAsync(int id, UpdateTruckDTO truckDTO);
        Task DeleteTruckAsync(int id);
    }
}
