using Enhanzer.POS.Application.Interfaces.Repositories;
using Enhanzer.POS.Domain.Entities;
using Enhanzer.POS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Infrastructure.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly ApplicationDbContext _context;
        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Item>> GetAllAsync()
        { 
            return await _context.Items.AsNoTracking().ToListAsync();
        }
    }
}
