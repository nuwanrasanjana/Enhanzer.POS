using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Domain.Entities
{
    public class Item
    {
        public Guid Id { get; set; }
        public string ItemName { get; set; } = string.Empty;
    }
}
