using Autho.JWT.Controllers;
using AutoMapper;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using WebApplication1.Helper;

namespace ShippingMode.Server.Start.Extensions
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Menu, RoleDataTableCommunication>()
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Path))
                .ForMember(dest => dest.Label, opt => opt.MapFrom(src => src.Label))
                .ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.Icon))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url));

            CreateMap<RuninOutboundResultController.Value, WebApplication1.DatabaseTables.Material>()
                .ForMember(dest => dest.MachineCode, opt => opt.MapFrom(src => src.MachineCode))
                .ForMember(dest => dest.CarrierCode, opt => opt.MapFrom(src => src.CarrierCode))
                .ForMember(dest => dest.ShelfCode, opt => opt.MapFrom(src => src.ShelfCode))
                .ForMember(dest => dest.OutboundLine, opt => opt.MapFrom(src => src.Line))
                .ForMember(dest => dest.Status, opt => opt.Ignore()) 
                .ForMember(dest => dest.RobotCode, opt => opt.Ignore())
                .ForMember(dest => dest.FristTimes, opt => opt.Ignore())
                .ForMember(dest => dest.SecondTimes, opt => opt.Ignore())
                .ForMember(dest => dest.ThirdTimes, opt => opt.Ignore())
                .ForMember(dest => dest.Description, opt => opt.Ignore())
                .ForMember(dest => dest.Size, opt => opt.Ignore())
                .ForMember(dest => dest.Weight, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.InitPriority, opt => opt.Ignore())
                .ForMember(dest => dest.Locations, opt => opt.Ignore())
                .ForMember(dest => dest.InboundRecords, opt => opt.Ignore())
                .ForMember(dest => dest.OutboundRecords, opt => opt.Ignore());

        }
    }
}
