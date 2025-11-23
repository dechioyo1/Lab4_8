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
    public class UserController : ControllerBase
    {


        [HttpPost]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]
        
        public async Task<ActionResult<User>> Create(User newUser)
        {
            UserService service = new UserService();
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
        public async Task<ActionResult<User>> GetAll()
        {
            UserService service = new UserService();
            List<User> a = await service.GetAllAsync();
            string str = a.ToJson();
            return Ok(str);
        }

        [HttpGet("{id}")]
        [Authorize]

        public async Task<ActionResult<User>> GetByID(string id)
        {
            UserService service = new UserService();
            User a = await service.GetByIdAsync(id);
            if (a != null) { return Ok(a.ToJson()); }
            else return NotFound("Нема такого користувача.");
        }
        [HttpPatch]
        [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.Manager)}")]

        public async Task<ActionResult<User>> Update(User user)
        {
            UserService service = new UserService();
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

        public async Task<ActionResult<User>> Delete(string id)
        {
            UserService service = new UserService();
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
