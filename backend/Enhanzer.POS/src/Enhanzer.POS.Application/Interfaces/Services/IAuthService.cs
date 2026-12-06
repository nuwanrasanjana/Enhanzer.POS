using Enhanzer.POS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> LoginAsync(LoginRequestDto loginRequest);
    }
}
