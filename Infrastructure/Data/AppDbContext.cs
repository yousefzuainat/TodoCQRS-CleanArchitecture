using Domain.Todos;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data;
using Application.Common.Interfaces;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options) , IAppDbcontext
{
    public DbSet<Todo> todos => Set<Todo>();

    public Task<int> SaveChangeAsync(CancellationToken cancellationToken)
    {
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoConfigurations).Assembly);
    }
}
