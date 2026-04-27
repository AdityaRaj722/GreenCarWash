using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/serviceplans")]
    [Authorize]
    public class ServicePlanController : ControllerBase
    {
        private readonly IServicePlanService _service;
 
        public ServicePlanController(IServicePlanService service)
        {
            _service = service;
        }
 
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.Get());
        }
 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var servicePlan = await _service.GetById(id);
            if (servicePlan == null) return NotFound();
            return Ok(servicePlan);
        }
 
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ServicePlan servicePlan)
        {
            var created = await _service.Create(servicePlan);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
 
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, ServicePlan servicePlan)
        {
            servicePlan.Id = id;
            var updated = await _service.Update(servicePlan);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
 
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}