namespace Presentation.Endpoints.Products.Update;

internal sealed class UpdateProductRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public List<string> Tags { get; set; } = [];
    public string ImagePath { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
}