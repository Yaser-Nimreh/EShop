namespace Presentation.Endpoints.Categories.Create;

internal sealed class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}