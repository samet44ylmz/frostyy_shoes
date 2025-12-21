using MuratYilmaz.Domain.Abstractions;

namespace MuratYilmaz.Domain.Entities;

public sealed class ContactInfo : Entity
{
    public string Title { get; set; } = string.Empty;       // Örn: "E-posta Gönder"
    public string Content { get; set; } = string.Empty;     // Örn: "info@ronex.com.tr"
    public string Description { get; set; } = string.Empty; // Örn: "Sorularınız için..."
    public string Icon { get; set; } = string.Empty;        // Örn: "bi bi-envelope" (Bootstrap Icon class'ı)
}