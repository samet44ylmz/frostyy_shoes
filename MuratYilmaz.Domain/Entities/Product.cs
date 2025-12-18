using MuratYilmaz.Domain.Abstractions;
using MuratYilmaz.Domain.Entities;

namespace MuratYilmaz.Domain.Entities;

public sealed class Product : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public string Gender { get; set; } = string.Empty;

    // EKSİK OLAN KISIM: Kategori İlişkisi
    public Guid? CategoryId { get; set; } // Hangi kategoriye ait olduğu
    public Category Category { get; set; } = default!; // Navigation Property
    public Guid? ProductTypeId { get; set; } // Hangi kategoriye ait olduğu
    public ProductType ProductType { get; set; } = default!; // Navigation Property
}