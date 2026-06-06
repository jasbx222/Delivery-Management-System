using System.Collections.Generic;
using System.Threading.Tasks;
using Delivery_Management_System.dto;
using Delivery_Management_System.Interface.Admin.V1.Delivery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Delivery_Management_System.Controller.Admin.V1.Delivery;

[ApiController]
[Route("api/v1/deliveries")]
[Authorize]
public class DeliveryController : ControllerBase
{
    private readonly IDelivery _deliveryService;

    public DeliveryController(IDelivery deliveryService)
    {
        _deliveryService = deliveryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeliveryResponse>>> GetAllDeliveries()
    {
        var deliveries = await _deliveryService.GetAllDeliveriesAsync<DeliveryResponse>();
        return Ok(deliveries);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DeliveryResponse>> GetDeliveryById(int id)
    {
        var delivery = await _deliveryService.GetDeliveryByIdAsync<DeliveryResponse>(id);
        if (delivery == null) return NotFound();
        return Ok(delivery);
    }

    [HttpPost]
    public async Task<ActionResult<DeliveryResponse>> CreateDelivery([FromBody] CreateDeliverydto delivery)
    {
        var createdDelivery = await _deliveryService.CreateDeliveryAsync<DeliveryResponse>(delivery);
        return CreatedAtAction(nameof(GetDeliveryById), new { id = createdDelivery.Id }, createdDelivery);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DeliveryResponse>> UpdateDelivery(int id, [FromBody] UpdateDeliverydto delivery)
    {
        var updatedDelivery = await _deliveryService.UpdateDeliveryAsync<DeliveryResponse>(id, delivery);
        if (updatedDelivery == null) return NotFound();
        return Ok(updatedDelivery);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteDelivery(int id)
    {
        var deleted = await _deliveryService.DeleteDeliveryAsync<bool>(id);
        if (deleted == null) return NotFound();
        return Ok(true);
    }
}
