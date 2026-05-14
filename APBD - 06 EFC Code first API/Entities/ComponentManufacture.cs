namespace APBD___06_EFC_Code_first_API.Entities;

public class ComponentManufacture
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly FoundationDate { get; set; }  = new DateOnly();
    
    
    public ICollection<Component> Components { get; set; } = [];
}