using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using UmrahBookingSystem.Application.DTOs.Activities;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Application.Mappings
{
    public class ActivityProfile : Profile
    {
        public ActivityProfile()
        {
            CreateMap<Activity, ActivityDto>()
                .ForMember(dest => dest.CityName,
                           opt => opt.MapFrom(src => src.Location.City.CityName))
                .ForMember(dest => dest.ThumbnailUrl,
                           opt => opt.MapFrom(src => src.ActivityImages
                                                .OrderBy(i => i.Id)
                                                .Select(i => i.ImageUrl)
                                                .FirstOrDefault()));

            CreateMap<Activity, UpdateActivityDto>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.Location.CityId))
                .ForMember(dest => dest.StreetName, opt => opt.MapFrom(src => src.Location.StreetName))
                .ForMember(dest => dest.DoorNumber, opt => opt.MapFrom(src => src.Location.DoorNumber))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.Location.PostalCode))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ActivityImages.OrderBy(i => i.Id)));

            CreateMap<ActivityImage, ActivityImageDto>();
        }
    }
}
