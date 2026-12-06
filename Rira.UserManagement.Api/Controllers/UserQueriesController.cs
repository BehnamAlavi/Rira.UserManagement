using Framework.Application;
using Framework.Core;
using Microsoft.AspNetCore.Mvc;
using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Application.Contracts.Queries;
using Rira.UserManagement.Application.Contracts.QueryHandlers;
using System.Runtime.CompilerServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

public class UserFindVm
{
    public string? UserId { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? NsNum { get; set; }

    public string? Email { get; set; }

}

namespace Rira.UserManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Route("usr")]
    public class UserQueriesController : ControllerBase
    {
        // GET: api/<UserCommandsController>

        private readonly IUserQueryHandler _userQueryHandler;

        public UserQueriesController(IUserQueryHandler userQueryHandler)
        {
            _userQueryHandler = userQueryHandler;
        }

        [HttpGet]
        [Route("get")]
        public async Task<IActionResult> Get([FromBody]UserFindVm userFindVm)
        {
            try
            {
                var result = await _userQueryHandler.HandleQuery(new FindUserBy { Email = userFindVm.Email, FName = userFindVm.Name, Id = userFindVm.UserId, LName = userFindVm.LastName, NSNumber = userFindVm.NsNum });
                return Ok(result.Data);
            }
            catch(Exception e)
            {
                return BadRequest("عملیات دریافت اطالعات کاربر لا خطا مواجه شد");
            }
        }

    }
}
