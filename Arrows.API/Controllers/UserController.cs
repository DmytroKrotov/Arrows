using Arrows.BLL.Interfaces;
using Arrows.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Arrows.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService=userService;
        }
        [Authorize(Roles =AppUsersRoles.Admin)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser([FromRoute]string id)
        {
            var result=await _userService.GetByIdAsync(id);
            if (!result.Status)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var result= await _userService.GetByIdAsync(userId);

            if (!result.Status)
            {
                return BadRequest(result);
            }
            return Ok(result.Value);
        }
        [Authorize(Roles =AppUsersRoles.Admin)]
        [HttpGet("roles/{name}")]
        public async Task<IActionResult> GetRoles([FromRoute]string name)
        {
            var result=await _userService.GetRolesAsync(name);
            if (!result.Status)
            { 
                return BadRequest(result); 
            }
            return Ok(result);
        }

        [Authorize(Roles =AppUsersRoles.Admin)]
        [HttpPost("addroles")]
        public async Task<IActionResult> AddRole([FromBody]string name, string role)
        {
            var resultUser=await _userService.GetByNameAsync(name);
            if (resultUser == null)
            {
                return NotFound(resultUser);
            }
            var addRoleResult = await _userService.AddToRoleAsync(name, role);
            if (!addRoleResult.Status)
            {
                return BadRequest(addRoleResult);
            }
            return Ok(addRoleResult);
        }
        
        
    }
}
