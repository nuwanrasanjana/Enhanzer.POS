using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Interfaces.Repositories
{
    public interface ILocationDetailRepository
    {
        Task<List<LocationDetail>> GetAllAsync();
        Task AddRangeAsync(List<LocationDetail> locationDetails);
        Task DeleteAllAsync();
    }
}
