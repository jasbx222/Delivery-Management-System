namespace Delivery_Management_System.Repository.Admin.V1.Driver;

using Delivery_Management_System.DataBase;
using Delivery_Management_System.Interface.Admin.V1.Driver;
using Delivery_Management_System.dto;
using AutoMapper;
using DeliveryManagementSystem.Interface;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

public class DriverRepository : IDriver
{
    private readonly DataContext _context;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;

    public DriverRepository(DataContext context, IMapper mapper, IConfiguration configuration, ICacheService cacheService)
    {
        _context = context;
        _mapper = mapper;
        _configuration = configuration;
        _cacheService = cacheService;
    }

    public Task<IEnumerable<DriverResponse>> GetAllDriversAsync<T>()
    {
        var cachedDrivers = _cacheService.GetData<List<DriverResponse>>("all_drivers").Result;
        if (cachedDrivers != null)
        {
            return Task.FromResult<IEnumerable<DriverResponse>>(cachedDrivers);
        }

        var drivers = _context.Drivers.ToList();
        var response = drivers.Select(d => _mapper.Map<DriverResponse>(d)).ToList();

        _cacheService.SetData("all_drivers", response, _configuration.GetValue<TimeSpan>("redis:TimeSpan", TimeSpan.FromMinutes(5)));
        return Task.FromResult<IEnumerable<DriverResponse>>(response);
    }

    public Task<DriverResponse?> GetDriverByIdAsync<T>(int id)
    {
        var cachedDriver = _cacheService.GetData<DriverResponse>($"driver_{id}").Result;
        if (cachedDriver != null)
        {
            return Task.FromResult<DriverResponse?>(cachedDriver);
        }

        var driver = _context.Drivers.FirstOrDefault(d => d.Id == id);
        if (driver == null) return Task.FromResult<DriverResponse?>(null);

        var response = _mapper.Map<DriverResponse>(driver);
        _cacheService.SetData($"driver_{id}", response, TimeSpan.FromMinutes(5));
        return Task.FromResult<DriverResponse?>(response);
    }

    public Task<DriverResponse> CreateDriverAsync<T>(CreateDriverdto driver)
    {
        if (driver == null) throw new ArgumentNullException(nameof(driver));

        var newDriver = new Delivery_Management_System.DataBase.Driver
        {
            Name = driver.Name,
            IsAvailable = driver.IsAvailable
        };

        _context.Drivers.Add(newDriver);
        _context.SaveChanges();

        _cacheService.RemoveData("all_drivers");

        var response = _mapper.Map<DriverResponse>(newDriver);
        return Task.FromResult(response);
    }

    public Task<DriverResponse?> UpdateDriverAsync<T>(int id, UpdateDriverdto driver)
    {
        var existingDriver = _context.Drivers.FirstOrDefault(d => d.Id == id);
        if (existingDriver == null) return Task.FromResult<DriverResponse?>(null);

        existingDriver.Name = driver.Name;
        existingDriver.IsAvailable = driver.IsAvailable;

        _context.SaveChanges();

        _cacheService.RemoveData("all_drivers");
        _cacheService.RemoveData($"driver_{id}");

        var response = _mapper.Map<DriverResponse>(existingDriver);
        return Task.FromResult<DriverResponse?>(response);
    }

    public Task<DriverResponse?> DeleteDriverAsync<T>(int id)
    {
        var driver = _context.Drivers.FirstOrDefault(d => d.Id == id);
        if (driver == null) return Task.FromResult<DriverResponse?>(null);

        _context.Drivers.Remove(driver);
        _context.SaveChanges();

        _cacheService.RemoveData("all_drivers");
        _cacheService.RemoveData($"driver_{id}");

        var response = _mapper.Map<DriverResponse>(driver);
        return Task.FromResult<DriverResponse?>(response);
    }
}
