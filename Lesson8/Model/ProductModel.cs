namespace Lesson8.Model;

public class ProductModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int IdCategory { get; set; }
}
