using System.ComponentModel.DataAnnotations;

namespace BlurApi.Models;

public class CreateEnterpriseRequest
{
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
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Vergi numarası 10 haneli olmalıdır")]
    public string TaxNumber { get; set; } = string.Empty;
    
    [Required]
    public string Province { get; set; } = string.Empty;
    
    [Required]
    public string District { get; set; } = string.Empty;
}

public class UpdateEnterpriseStatusRequest
{
    public bool Disabled { get; set; }
}

public class EnterpriseResponse
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public bool Verified { get; set; }
    public string Address { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public TaxAddress TaxAddress { get; set; } = new TaxAddress();
    public DateTime CreatedAt { get; set; }
    public bool Disabled { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public class PaginatedResponse<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

public class ApiError
{
    public string Detail { get; set; } = string.Empty;
}
