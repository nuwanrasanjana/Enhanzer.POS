using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Interfaces.Services
{
    public interface ILocationDetailService
    {
        Task<List<LocationDetail>> GetLocationDetailsAsync();
        Task SaveLocationDetailsAsync(List<LocationDetail> locationDetails);
        Task DeleteAllLocationDetailsAsync();
    }
}
