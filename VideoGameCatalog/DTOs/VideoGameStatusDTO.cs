using VideoGameCatalog.Models;

namespace VideoGameCatalog.DTOs;

public class VideoGameStatusDTO
{
    public PlayStatus Status { get; set; } = PlayStatus.Playing;
}
