using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.DriverDTOs
{
    public class DriverDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
