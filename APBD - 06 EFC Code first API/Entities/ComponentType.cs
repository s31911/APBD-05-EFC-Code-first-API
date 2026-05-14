namespace APBD___06_EFC_Code_first_API.Entities;

public class ComponentType
{
    public int Id { get; set; }
    public string Abbreviation  { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    public ICollection<Component> Components { get; set; } = [];
}