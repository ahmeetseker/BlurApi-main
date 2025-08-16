using System.ComponentModel.DataAnnotations;

namespace BlurApi.Models;

public class Enterprise
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [RegularExpression(@"^90\d{10}$", ErrorMessage = "Telefon numarası 90 ile başlayan 12 haneli olmalıdır")]
    public string Phone { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Range(0, double.MaxValue)]
    public decimal Balance { get; set; } = 0;
    
    public bool Verified { get; set; } = true;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Vergi numarası 10 haneli olmalıdır")]
    public string TaxNumber { get; set; } = string.Empty;
    
    public TaxAddress TaxAddress { get; set; } = new TaxAddress();
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public bool Disabled { get; set; } = false;
}

public class TaxAddress
{
    [Required]
    public string Province { get; set; } = string.Empty;
    
    [Required]
    public string District { get; set; } = string.Empty;
}
