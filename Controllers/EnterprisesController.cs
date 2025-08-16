using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlurApi.Data;
using BlurApi.Models;

namespace BlurApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnterprisesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EnterprisesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<EnterpriseResponse>>>> GetEnterprises(
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortOrder = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        [FromQuery] bool? isActive = null)
    {
        try
        {
            var query = _context.Enterprises.AsQueryable();

            // Arama filtresi - büyük küçük harf duyarsız
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(e => 
                    e.Title.ToLower().Contains(searchLower) ||
                    e.Email.ToLower().Contains(searchLower) ||
                    e.Phone.Contains(search) ||  // Telefon numarası için case sensitivity gerekli değil
                    e.TaxNumber.Contains(search) ||  // Vergi numarası için case sensitivity gerekli değil
                    e.TaxAddress.Province.ToLower().Contains(searchLower) ||
                    e.TaxAddress.District.ToLower().Contains(searchLower));
            }

            // Aktif/Devre Dışı filtresi
            if (isActive.HasValue)
            {
                query = query.Where(e => e.Disabled != isActive.Value);
            }

            // Sıralama
            query = sortBy?.ToLower() switch
            {
                "title" => sortOrder?.ToLower() == "asc" ? query.OrderBy(e => e.Title) : query.OrderByDescending(e => e.Title),
                "balance" => sortOrder?.ToLower() == "asc" ? query.OrderBy(e => e.Balance) : query.OrderByDescending(e => e.Balance),
                "email" => sortOrder?.ToLower() == "asc" ? query.OrderBy(e => e.Email) : query.OrderByDescending(e => e.Email),
                "createdat" or "created" => sortOrder?.ToLower() == "asc" ? query.OrderBy(e => e.CreatedAt) : query.OrderByDescending(e => e.CreatedAt),
                _ => query.OrderByDescending(e => e.CreatedAt)
            };

            // Toplam kayıt sayısı
            var totalCount = await query.CountAsync();

            // Pagination
            var enterprises = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = enterprises.Select(e => new EnterpriseResponse
            {
                Id = e.Id,
                Title = e.Title,
                Phone = e.Phone,
                Email = e.Email,
                Balance = e.Balance,
                Verified = e.Verified,
                Address = e.Address,
                TaxNumber = e.TaxNumber,
                TaxAddress = e.TaxAddress,
                CreatedAt = e.CreatedAt,
                Disabled = e.Disabled
            }).ToList();

            var paginatedResponse = new PaginatedResponse<EnterpriseResponse>
            {
                Data = response,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                HasNextPage = page < (int)Math.Ceiling((double)totalCount / pageSize),
                HasPreviousPage = page > 1
            };

            return Ok(new ApiResponse<PaginatedResponse<EnterpriseResponse>>
            {
                Success = true,
                Message = "Şirketler başarıyla listelendi",
                Data = paginatedResponse
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiError { Detail = "Şirketler listesi alınırken hata oluştu" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<EnterpriseResponse>>> GetEnterprise(string id)
    {
        try
        {
            var enterprise = await _context.Enterprises.FindAsync(id);
            
            if (enterprise == null)
            {
                return NotFound(new ApiError { Detail = "Şirket bulunamadı" });
            }

            var response = new EnterpriseResponse
            {
                Id = enterprise.Id,
                Title = enterprise.Title,
                Phone = enterprise.Phone,
                Email = enterprise.Email,
                Balance = enterprise.Balance,
                Verified = enterprise.Verified,
                Address = enterprise.Address,
                TaxNumber = enterprise.TaxNumber,
                TaxAddress = enterprise.TaxAddress,
                CreatedAt = enterprise.CreatedAt,
                Disabled = enterprise.Disabled
            };

            return Ok(new ApiResponse<EnterpriseResponse>
            {
                Success = true,
                Message = "Şirket başarıyla getirildi",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiError { Detail = "Şirket bilgisi alınırken hata oluştu" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<EnterpriseResponse>>> CreateEnterprise(CreateEnterpriseRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new ApiError { Detail = string.Join(", ", errors) });
            }

            // Email ve vergi numarası benzersizlik kontrolü
            var existingEnterprise = await _context.Enterprises
                .FirstOrDefaultAsync(e => e.Email == request.Email || e.TaxNumber == request.TaxNumber);
            
            if (existingEnterprise != null)
            {
                return BadRequest(new ApiError { Detail = "Bu email veya vergi numarası ile kayıtlı şirket zaten mevcut" });
            }

            var enterprise = new Enterprise
            {
                Id = Guid.NewGuid().ToString(),
                Title = request.Title,
                Phone = request.Phone,
                Email = request.Email,
                Balance = request.Balance,
                Verified = true,
                Address = request.Address,
                TaxNumber = request.TaxNumber,
                TaxAddress = new TaxAddress
                {
                    Province = request.Province,
                    District = request.District
                },
                CreatedAt = DateTime.Now,
                Disabled = false
            };

            _context.Enterprises.Add(enterprise);
            await _context.SaveChangesAsync();

            var response = new EnterpriseResponse
            {
                Id = enterprise.Id,
                Title = enterprise.Title,
                Phone = enterprise.Phone,
                Email = enterprise.Email,
                Balance = enterprise.Balance,
                Verified = enterprise.Verified,
                Address = enterprise.Address,
                TaxNumber = enterprise.TaxNumber,
                TaxAddress = enterprise.TaxAddress,
                CreatedAt = enterprise.CreatedAt,
                Disabled = enterprise.Disabled
            };

            return CreatedAtAction(nameof(GetEnterprise), new { id = enterprise.Id }, new ApiResponse<EnterpriseResponse>
            {
                Success = true,
                Message = "Şirket başarıyla oluşturuldu",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiError { Detail = "Şirket oluşturulurken hata oluştu" });
        }
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse<EnterpriseResponse>>> UpdateEnterpriseStatus(string id, UpdateEnterpriseStatusRequest request)
    {
        try
        {
            var enterprise = await _context.Enterprises.FindAsync(id);
            
            if (enterprise == null)
            {
                return NotFound(new ApiError { Detail = "Şirket bulunamadı" });
            }

            enterprise.Disabled = request.Disabled;
            await _context.SaveChangesAsync();

            var response = new EnterpriseResponse
            {
                Id = enterprise.Id,
                Title = enterprise.Title,
                Phone = enterprise.Phone,
                Email = enterprise.Email,
                Balance = enterprise.Balance,
                Verified = enterprise.Verified,
                Address = enterprise.Address,
                TaxNumber = enterprise.TaxNumber,
                TaxAddress = enterprise.TaxAddress,
                CreatedAt = enterprise.CreatedAt,
                Disabled = enterprise.Disabled
            };

            return Ok(new ApiResponse<EnterpriseResponse>
            {
                Success = true,
                Message = $"Şirket durumu başarıyla {(request.Disabled ? "devre dışı bırakıldı" : "aktifleştirildi")}",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiError { Detail = "Şirket durumu güncellenirken hata oluştu" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteEnterprise(string id)
    {
        try
        {
            var enterprise = await _context.Enterprises.FindAsync(id);
            
            if (enterprise == null)
            {
                return NotFound(new ApiError { Detail = "Şirket bulunamadı" });
            }

            _context.Enterprises.Remove(enterprise);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Şirket başarıyla silindi",
                Data = null
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiError { Detail = "Şirket silinirken hata oluştu" });
        }
    }
}
