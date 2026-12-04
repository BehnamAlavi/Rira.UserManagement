using Framework.Core;

namespace Rira.UserManagement.Application.Contracts.Commands
{
    public class CreateUser : ICommand
    {
        public Guid? UserId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public string? Email { get; set; }

        public string NSNumber { get; set; }
    }
}
