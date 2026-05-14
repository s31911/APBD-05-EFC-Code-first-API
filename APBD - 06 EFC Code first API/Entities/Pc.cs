namespace APBD___06_EFC_Code_first_API.Entities;

public class Pc
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public bool Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock  { get; set; }

    public ICollection<PcComponent> PcComponents { get; set; } = [];


}
