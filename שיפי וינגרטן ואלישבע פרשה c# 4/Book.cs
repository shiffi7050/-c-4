using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2
{
    public class Book:Product
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string Type { get; set; }
        public bool IsHardcover { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, Price: {Price}, Id: {Id}, BookName: {BookName}, Type: {Type}";

            //return base.Name + base.Price + Id + BookName + Type;
        }
    }
}
