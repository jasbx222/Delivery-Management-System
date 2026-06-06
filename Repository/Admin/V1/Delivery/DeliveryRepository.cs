namespace Delivery_Management_System.Repository.Admin.V1.Delivery;

using Delivery_Management_System.DataBase;
using Delivery_Management_System.Interface.Admin.V1.Delivery;
using Delivery_Management_System.dto;
using AutoMapper;
using DeliveryManagementSystem.Interface;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

public class DeliveryRepository : IDelivery
{
    private readonly DataContext _context;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;

    public DeliveryRepository(DataContext context, IMapper mapper, IConfiguration configuration, ICacheService cacheService)
    {
        _context = context;
        _mapper = mapper;
        _configuration = configuration;
        _cacheService = cacheService;
    }

    public Task<IEnumerable<DeliveryResponse>> GetAllDeliveriesAsync<T>()
    {
        var cachedDeliveries = _cacheService.GetData<List<DeliveryResponse>>("all_deliveries").Result;
        if (cachedDeliveries != null)
        {
            return Task.FromResult<IEnumerable<DeliveryResponse>>(cachedDeliveries);
        }

        var deliveries = _context.Deliveries.ToList();
        var response = deliveries.Select(d => _mapper.Map<DeliveryResponse>(d)).ToList();

        _cacheService.SetData("all_deliveries", response, _configuration.GetValue<TimeSpan>("redis:TimeSpan", TimeSpan.FromMinutes(5)));
        return Task.FromResult<IEnumerable<DeliveryResponse>>(response);
    }

    public Task<DeliveryResponse?> GetDeliveryByIdAsync<T>(int id)
    {
        var cachedDelivery = _cacheService.GetData<DeliveryResponse>($"delivery_{id}").Result;
        if (cachedDelivery != null)
        {
            return Task.FromResult<DeliveryResponse?>(cachedDelivery);
        }

        var delivery = _context.Deliveries.FirstOrDefault(d => d.Id == id);
        if (delivery == null) return Task.FromResult<DeliveryResponse?>(null);

        var response = _mapper.Map<DeliveryResponse>(delivery);
        _cacheService.SetData($"delivery_{id}", response, TimeSpan.FromMinutes(5));
        return Task.FromResult<DeliveryResponse?>(response);
    }

    public Task<DeliveryResponse> CreateDeliveryAsync<T>(CreateDeliverydto delivery)
    {
        if (delivery == null) throw new ArgumentNullException(nameof(delivery));

        var newDelivery = new Delivery_Management_System.DataBase.Delivery
        {
            OrderId = delivery.OrderId,
            DriverId = delivery.DriverId,
            EstimatedMinutes = delivery.EstimatedMinutes
        };

        _context.Deliveries.Add(newDelivery);
        _context.SaveChanges();

        _cacheService.RemoveData("all_deliveries");

        var response = _mapper.Map<DeliveryResponse>(newDelivery);
        return Task.FromResult(response);
    }

    public Task<DeliveryResponse?> UpdateDeliveryAsync<T>(int id, UpdateDeliverydto delivery)
    {
        var existingDelivery = _context.Deliveries.FirstOrDefault(d => d.Id == id);
        if (existingDelivery == null) return Task.FromResult<DeliveryResponse?>(null);

        existingDelivery.DriverId = delivery.DriverId;
        existingDelivery.EstimatedMinutes = delivery.EstimatedMinutes;
        existingDelivery.DeliveredAt = delivery.DeliveredAt;

        _context.SaveChanges();

        _cacheService.RemoveData("all_deliveries");
        _cacheService.RemoveData($"delivery_{id}");

        var response = _mapper.Map<DeliveryResponse>(existingDelivery);
        return Task.FromResult<DeliveryResponse?>(response);
    }

    public Task<DeliveryResponse?> DeleteDeliveryAsync<T>(int id)
    {
        var delivery = _context.Deliveries.FirstOrDefault(d => d.Id == id);
        if (delivery == null) return Task.FromResult<DeliveryResponse?>(null);

        _context.Deliveries.Remove(delivery);
        _context.SaveChanges();

        _cacheService.RemoveData("all_deliveries");
        _cacheService.RemoveData($"delivery_{id}");

        var response = _mapper.Map<DeliveryResponse>(delivery);
        return Task.FromResult<DeliveryResponse?>(response);
    }
}
