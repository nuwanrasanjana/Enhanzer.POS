using Enhanzer.POS.Application.Interfaces.Repositories;
using Enhanzer.POS.Application.Interfaces.Services;
using Enhanzer.POS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Application.Services
{
    public class LocationDetailService : ILocationDetailService
    {
        private readonly ILocationDetailRepository _locationDetailRepository;
        public LocationDetailService(ILocationDetailRepository locationDetailRepository)
        {
            _locationDetailRepository = locationDetailRepository;
        }
        public async Task<List<LocationDetail>> GetLocationDetailsAsync()
        {
            return await _locationDetailRepository.GetAllAsync();
        }
        public async Task SaveLocationDetailsAsync(List<LocationDetail> locationDetails)
        {
            await _locationDetailRepository.AddRangeAsync(locationDetails);
        }
        public async Task DeleteAllLocationDetailsAsync()
        {
            await _locationDetailRepository.DeleteAllAsync();
        }
    }
}
