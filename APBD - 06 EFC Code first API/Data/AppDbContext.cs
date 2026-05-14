using APBD___06_EFC_Code_first_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD___06_EFC_Code_first_API.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext() { }

    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }
    
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<PcComponent>  PcComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacture>  ComponentManufactures { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}