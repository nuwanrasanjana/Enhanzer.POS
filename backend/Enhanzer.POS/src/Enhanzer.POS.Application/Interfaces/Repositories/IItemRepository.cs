using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Interfaces.Repositories
{
    public interface IItemRepository
    {
        Task<List<Item>> GetAllAsync();
    }
}
