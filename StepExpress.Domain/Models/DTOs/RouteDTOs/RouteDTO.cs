using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
    public class RouteDTO
    {

        public int Id { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public bool Complated { get; set; }
        public double Distance { get; set; }
        public DriverDTO Driver { get; set; }
        public TruckDTO Truck { get; set; }


    }
}
