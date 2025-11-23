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
    public class FoodController : ControllerBase
    {


        [HttpPost] 
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]
        public async Task<ActionResult<Food>> Create(Food newUser)
        {
            var service = new FoodService();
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
        public async Task<ActionResult<Food>> GetAll()
        {
            var service = new FoodService();
            List<Food> a = await service.GetAllAsync();
            string str = a.ToJson();
            return Ok(str);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Food>> GetByID(string id)
        {
            var service = new FoodService();
            Food a = await service.GetByIdAsync(id);
            if (a != null) { return Ok(a.ToJson()); }
            else return NotFound("Нема такого користувача.");
        }
        [HttpPatch]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]
        public async Task<ActionResult<Food>> Update(Food user)
        {
            var service = new FoodService();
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
        public async Task<ActionResult<Food>> Delete(string id)
        {
            var service = new FoodService();
            try
            {
                await service.DeleteAsync(id);
                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return NotFound(ex);
            }
        }
    }
}
