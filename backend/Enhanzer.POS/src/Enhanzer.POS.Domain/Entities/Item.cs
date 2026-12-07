using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Domain.Entities
{
    public class Item : BaseEntity
    {
        public string ItemName { get; set; } = string.Empty;
    }
}
