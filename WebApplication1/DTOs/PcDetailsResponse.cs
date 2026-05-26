using System;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.DTOs;

public record PcDetailsResponse(
    int Id,
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    ICollection<PcComponentResponse> PcComponents
    );