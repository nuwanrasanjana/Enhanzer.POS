using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Interfaces.Services
{
    public interface IItemService
    {
        Task<List<Item>> GetItemsAsync();
    }
}
