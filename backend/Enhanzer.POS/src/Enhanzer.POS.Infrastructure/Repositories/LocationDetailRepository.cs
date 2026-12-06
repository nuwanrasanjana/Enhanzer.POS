using Enhanzer.POS.Application.Interfaces.Repositories;
using Enhanzer.POS.Domain.Entities;
using Enhanzer.POS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Enhanzer.POS.Infrastructure.Repositories
{
    public class LocationDetailRepository : ILocationDetailRepository
    {
        private readonly ApplicationDbContext _context;
        public LocationDetailRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<LocationDetail>> GetAllAsync()
        {
            return await _context.LocationDetails.AsNoTracking().ToListAsync();
        }
        public async Task AddRangeAsync(List<LocationDetail> locationDetails)
        {
            await _context.LocationDetails.AddRangeAsync(locationDetails);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAllAsync()
        {
            List<LocationDetail> existingLocationDetails = await _context.LocationDetails.ToListAsync();
            if (existingLocationDetails.Any())
            {
                _context.LocationDetails.RemoveRange(existingLocationDetails);
                await _context.SaveChangesAsync();
            }
        }
    }
}
