namespace TableX_API.DTOs;

public class ProductoDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}
