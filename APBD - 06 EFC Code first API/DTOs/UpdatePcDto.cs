namespace APBD___06_EFC_Code_first_API.DTOs;

public class UpdatePcDto
{
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public bool Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock  { get; set; }
    
}