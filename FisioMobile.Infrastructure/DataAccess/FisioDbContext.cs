namespace FisioMobile.Infrastructure.DataAccess;

using Microsoft.EntityFrameworkCore;

public class FisioDbContext : DbContext
{
    public FisioDbContext(DbContextOptions<FisioDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FisioDbContext).Assembly);
    }
}
