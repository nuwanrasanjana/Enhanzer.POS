using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Domain.Entities
{
    public class LocationDetail
    {
        public Guid Id { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
    }
}
