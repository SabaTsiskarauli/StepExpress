using AutoMapper;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterDTO, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
            CreateMap<ApplicationUser, RegisterDTO>();
            CreateMap<ApplicationUser, LoginDTO>().ReverseMap();
        }
    }
}
