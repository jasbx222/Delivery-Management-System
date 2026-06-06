using AutoMapper;
using Delivery_Management_System.DataBase;
using Delivery_Management_System.dto;
using Delivery_Management_System.Models;

/// <summary>
/// Defines the object-to-object mappings used by AutoMapper.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerResponse>();
        CreateMap<Orders, OrdersResponse>();
        CreateMap<Driver, DriverResponse>();
        CreateMap<Delivery, DeliveryResponse>();
    }
}