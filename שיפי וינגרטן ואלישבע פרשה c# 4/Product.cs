using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2
{
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public string Company { get; set; }
        public string Supplier { get; set; } = string.Empty;
    }
}
