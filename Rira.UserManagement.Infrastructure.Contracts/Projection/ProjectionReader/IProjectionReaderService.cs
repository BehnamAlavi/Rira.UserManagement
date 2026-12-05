using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.ProjectionReader
{
    public interface IProjectionReaderService
    {
        Task ReadAndPublish();
    }
}
