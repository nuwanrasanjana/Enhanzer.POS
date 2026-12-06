using Enhanzer.POS.Application.Interfaces.Repositories;
using Enhanzer.POS.Application.Interfaces.Services;
using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }
        public async Task<List<Item>> GetItemsAsync()
        {
            return await _itemRepository.GetAllAsync();
        }
    }
}
