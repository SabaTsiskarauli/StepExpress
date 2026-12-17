using AutoMapper;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
    public class TruckProfile : Profile
    {

        public TruckProfile()
        {
            CreateMap<Truck, TruckDTO>();
            CreateMap<TruckDTO, Truck>();
            CreateMap<UpdateTruckDTO, Truck>().ReverseMap();
            CreateMap<CreateTruckDTO, Truck>().ReverseMap();
            
        }


    }
}
