using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD___06_EFC_Code_first_API.Entities;

public class PcComponentConfiguration : IEntityTypeConfiguration<PcComponent>
{
    public void Configure(EntityTypeBuilder<PcComponent> builder)
    {
        builder.HasKey(c => new { c.PcId, c.ComponentCode });
        builder.Property(x => x.ComponentCode).HasColumnType("char(10)");
        
        // boje sie ze to ma tendencje buggo genne
        
        builder.HasOne(c=>c.Pc)
            .WithMany(pc => pc.PcComponents)
            .HasForeignKey(f=>f.PcId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(c=>c.Component)
            .WithMany(pc => pc.PcComponents)
            .HasForeignKey(f=>f.ComponentCode)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("PcComponents");

        builder.HasData(new List<PcComponent>()
        {
            new PcComponent()
            {
                PcId = 1,
                ComponentCode = "CPU001",
                Amount = 1
            },
            new PcComponent()
            {
                PcId = 1,
                ComponentCode = "GPU001",
                Amount = 1
            },
            new PcComponent()
            {
                PcId = 2,
                ComponentCode = "RAM001",
                Amount = 2
            },
            new PcComponent()
            {
                PcId = 3,
                ComponentCode = "SSD001",
                Amount = 1
            },
            new PcComponent()
            {
                PcId = 4,
                ComponentCode = "PSU001",
                Amount = 1
            }
        });

    }
}