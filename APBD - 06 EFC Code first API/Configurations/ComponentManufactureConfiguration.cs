using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD___06_EFC_Code_first_API.Entities;

public class ComponentManufactureConfiguration : IEntityTypeConfiguration<ComponentManufacture>
{
    public void Configure(EntityTypeBuilder<ComponentManufacture> builder)
    {
        builder.HasKey(x=>x.Id);
        builder.Property(x=>x.Abbreviation).HasMaxLength(30);
        builder.Property(x=>x.FullName).HasMaxLength(300);
        builder.Property(x=>x.FoundationDate).HasColumnType("date");
        
        builder.ToTable("ComponentManufactures");
        

        builder.HasData(new List<ComponentManufacture>()
        {
            new ComponentManufacture()
            {
                Id = 1,
                Abbreviation = "INTEL",
                FullName = "Intel Corporation",
                FoundationDate = new DateOnly(1968, 7, 18)
            },
            new ComponentManufacture()
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new ComponentManufacture()
            {
                Id = 3,
                Abbreviation = "NVIDIA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateOnly(1993, 4, 5)
            },
            new ComponentManufacture()
            {
                Id = 4,
                Abbreviation = "SAMSUNG",
                FullName = "Samsung Electronics",
                FoundationDate = new DateOnly(1969, 1, 13)
            },
            new ComponentManufacture()
            {
                Id = 5,
                Abbreviation = "CORSAIR",
                FullName = "Corsair Gaming Inc.",
                FoundationDate = new DateOnly(1994, 1, 1)
            }
        });
    }
}