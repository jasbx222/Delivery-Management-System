using System.Collections.Generic;
using System.Threading.Tasks;
using Delivery_Management_System.dto;
using Delivery_Management_System.Interface.Admin.V1.Driver;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Delivery_Management_System.Controller.Admin.V1.Driver;

[ApiController]
[Route("api/v1/drivers")]
[Authorize]
public class DriverController : ControllerBase
{
    private readonly IDriver _driverService;

    public DriverController(IDriver driverService)
    {
        _driverService = driverService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DriverResponse>>> GetAllDrivers()
    {
        var drivers = await _driverService.GetAllDriversAsync<DriverResponse>();
        return Ok(drivers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DriverResponse>> GetDriverById(int id)
    {
        var driver = await _driverService.GetDriverByIdAsync<DriverResponse>(id);
        if (driver == null) return NotFound();
        return Ok(driver);
    }

    [HttpPost]
    public async Task<ActionResult<DriverResponse>> CreateDriver([FromBody] CreateDriverdto driver)
    {
        var createdDriver = await _driverService.CreateDriverAsync<DriverResponse>(driver);
        return CreatedAtAction(nameof(GetDriverById), new { id = createdDriver.Id }, createdDriver);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DriverResponse>> UpdateDriver(int id, [FromBody] UpdateDriverdto driver)
    {
        var updatedDriver = await _driverService.UpdateDriverAsync<DriverResponse>(id, driver);
        if (updatedDriver == null) return NotFound();
        return Ok(updatedDriver);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteDriver(int id)
    {
        var deleted = await _driverService.DeleteDriverAsync<bool>(id);
        if (deleted == null) return NotFound();
        return Ok(true);
    }
}
