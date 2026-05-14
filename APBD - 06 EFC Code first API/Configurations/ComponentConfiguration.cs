using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD___06_EFC_Code_first_API.Entities;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(c => c.Code);
        builder.Property(x => x.Code).HasColumnType("char(10)");
        builder.Property(x => x.Name).HasMaxLength(300);
        builder.Property(x => x.Description).HasColumnType("varchar(max)");
        
        
        builder.HasOne(c=>c.ComponentType)
            .WithMany(c=>c.Components)
            .HasForeignKey(ct => ct.ComponentTypeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(c=> c.ComponentManufacture)
            .WithMany(c=>c.Components)
            .HasForeignKey(c=>c.ComponentManufacturerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("Components");
        
        builder.HasData(new List<Component>()
        {
            new Component()
            {
                Code = "CPU001",
                Name = "Intel Core i9-13900K",
                Description = "High-end desktop processor",
                ComponentManufacturerId = 1,
                ComponentTypeId = 1
            },
            new Component()
            {
                Code = "GPU001",
                Name = "NVIDIA RTX 4090",
                Description = "Flagship graphics card",
                ComponentManufacturerId = 3,
                ComponentTypeId = 2
            },
            new Component()
            {
                Code = "RAM001",
                Name = "Corsair Vengeance 32GB",
                Description = "DDR5 memory kit",
                ComponentManufacturerId = 5,
                ComponentTypeId = 3
            },
            new Component()
            {
                Code = "SSD001",
                Name = "Samsung 990 Pro 1TB",
                Description = "High-speed NVMe SSD",
                ComponentManufacturerId = 4,
                ComponentTypeId = 4
            },
            new Component()
            {
                Code = "PSU001",
                Name = "Corsair RM850x",
                Description = "850W modular power supply",
                ComponentManufacturerId = 5,
                ComponentTypeId = 5
            }
        });


    }
}