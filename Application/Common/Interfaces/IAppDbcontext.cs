using Domain.Todos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface IAppDbcontext
    {
        DbSet<Todo> todos { get; }


        Task<int> SaveChangeAsync(CancellationToken cancellationToken);
    }
}
