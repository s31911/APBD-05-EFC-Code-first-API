using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD___06_EFC_Code_first_API.Entities;

public class ComponentTypeConfiguration : IEntityTypeConfiguration<ComponentType>
{
    public void Configure(EntityTypeBuilder<ComponentType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Abbreviation).HasMaxLength(30);
        builder.Property(x => x.Name).HasMaxLength(150);
        
        builder.ToTable("ComponentTypes");
        

        builder.HasData(new List<ComponentType>()
        {
            new ComponentType()
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType()
            {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Graphics Card"
            },
            new ComponentType()
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Random Access Memory"
            },
            new ComponentType()
            {
                Id = 4,
                Abbreviation = "SSD",
                Name = "Solid State Drive"
            },
            new ComponentType()
            {
                Id = 5,
                Abbreviation = "PSU",
                Name = "Power Supply Unit"
            }
        });


    }
}