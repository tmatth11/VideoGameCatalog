using System.ComponentModel.DataAnnotations;
using VideoGameCatalog.Models;

namespace VideoGameCatalog.DTOs;

public class VideoGameDTO
{
    [Required(ErrorMessage = "Error: Title is required")]
    [StringLength(100, MinimumLength = 1)]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Error: Platform is required")]
    [StringLength(100, MinimumLength = 1)]
    public string? Platform { get; set; }

    [Range(0.00, 1000.00, ErrorMessage = "Price must be between $0.00 and $1000.00")]
    public decimal Price { get; set; } = 0.00m;

    public PlayStatus Status { get; set; } = PlayStatus.Playing;
}
