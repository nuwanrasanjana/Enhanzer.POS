using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.DTOs
{
    public class LoginResponseDTO
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
