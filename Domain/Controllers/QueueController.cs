using MIA_Lab4_4.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.RegularExpressions;
using MIA_Lab4_4.Services;
using System.Threading.Tasks;
using MongoDB.Bson;
using Microsoft.AspNetCore.Authorization;
namespace MIA_Lab4_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QueueController : ControllerBase
    {


        [HttpPost]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]
        
        public async Task<ActionResult<Queue>> Create(Queue newUser)
        {
            QueueService service = new QueueService();
            try
            {
                await service.CreateAsync(newUser);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<Queue>> GetAll()
        {
            var service = new QueueService();
            List<Queue> a = await service.GetAllAsync();
            string str = a.ToJson();
            return Ok(str);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Queue>> GetByID(string id)
        {
            QueueService service = new QueueService();
            Queue a = await service.GetByIdAsync(id);
            if (a != null) { return Ok(a.ToJson()); }
            else return NotFound("Нема такої черги.");
        }
        [HttpPatch]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]

        public async Task<ActionResult<Queue>> Update(Queue user)
        {
            var service = new QueueService();
            try
            {
                await service.UpdateAsync(user);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex);
            }
        }
        [HttpDelete]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]

        public async Task<ActionResult<Queue>> Delete(string id)
        {
            var service = new QueueService();
            try
            {
                service.DeleteAsync(id);
                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return NotFound(ex);
            }
        }
    }
}
