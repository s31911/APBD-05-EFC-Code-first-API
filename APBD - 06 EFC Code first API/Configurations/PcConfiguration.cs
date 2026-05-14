using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD___06_EFC_Code_first_API.Entities;

public class PcConfiguration : IEntityTypeConfiguration<Pc>
{
    public void Configure(EntityTypeBuilder<Pc> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x=> x.Weight).HasColumnType("decimal(5,2)");
        builder.Property(x=> x.CreatedAt).HasColumnType("datetime");
        
        // dobre pytanie czy musze tutaj wiecej dodawac ogolnie to nie wydaje mi sie
        
        builder.ToTable("Pcs");

        builder.HasData(new List<Pc>()
        {
            new Pc()
            {
                Id = 1,
                Name = "Gaming Beast X1",
                Weight = 12.5f,
                Warranty = true,
                CreatedAt = new DateTime(2024, 1, 15),
                Stock = 10
            },
            new Pc()
            {
                Id = 2,
                Name = "Office Pro 3000",
                Weight = 8.2f,
                Warranty = true,
                CreatedAt = new DateTime(2024, 2, 10),
                Stock = 25
            },
            new Pc()
            {
                Id = 3,
                Name = "Mini Compact",
                Weight = 4.7f,
                Warranty = false,
                CreatedAt = new DateTime(2023, 11, 5),
                Stock = 7
            },
            new Pc()
            {
                Id = 4,
                Name = "Workstation Ultra",
                Weight = 15.3f,
                Warranty = true,
                CreatedAt = new DateTime(2024, 3, 20),
                Stock = 5
            },
            new Pc()
            {
                Id = 5,
                Name = "Budget Home PC",
                Weight = 6.9f,
                Warranty = false,
                CreatedAt = new DateTime(2023, 12, 1),
                Stock = 18
            }
        });
    }
}