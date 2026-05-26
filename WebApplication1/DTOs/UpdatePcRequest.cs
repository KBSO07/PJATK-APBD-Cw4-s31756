using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public record UpdatePcRequest(
    [MaxLength(50)] string Name,
    double Weight,
    int Warranty,
    int Stock
    );
