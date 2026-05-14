namespace APBD___06_EFC_Code_first_API.Entities;

public class Component
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ComponentManufacturerId { get; set; }
    public int ComponentTypeId { get; set; }

    public ComponentType ComponentType { get; set; } = null!;
    public ComponentManufacture ComponentManufacture { get; set; } = null!;
    public ICollection<PcComponent> PcComponents { get; set; } = [];
}