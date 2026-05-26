using System;

namespace WebApplication1.DTOs;

public record PcResponse(
    int Id,
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
    );