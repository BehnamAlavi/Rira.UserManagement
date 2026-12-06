using Framework.Core;
using Microsoft.AspNetCore.Mvc;
using Rira.UserManagement.Application.Contracts.Commands;
using System.Runtime.CompilerServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

public class UserCreateVm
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
    public class UserCommandsController : ControllerBase
    {
        // GET: api/<UserCommandsController>

        private readonly ICommandBus _commandBus;

        public UserCommandsController(ICommandBus commandBus)
        {
            _commandBus = commandBus;
        }

        [HttpPost]
        [Route("crt")]
        public async Task<IActionResult> Post([FromBody]UserCreateVm userCreateVm)
        {
            try
            {
                var command = new CreateUser { Name = userCreateVm.Name, LastName= userCreateVm.LastName, NSNumber = userCreateVm.NsNum, Email=userCreateVm.Email };
                await _commandBus.Dispatch<CreateUser>(command);

                return Ok("اطلاعات کاربر دریافت شد، برای ویرایش حذف میتوانید از صفحه مربوطه به این عملیات اقدام نمایید.");
            }
            catch(Exception e)
            {
                return BadRequest("بروز خطا در سمت سرور");
            }
        }

        // PUT api/<UserCommandsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UserCommandsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
