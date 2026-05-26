using System;

namespace WebApplication1.Exceptions;

public class PcNotFoundException(string message) : Exception(message)
{
    
}