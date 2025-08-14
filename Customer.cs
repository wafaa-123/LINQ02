using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ02
{
    internal class Customer
    {
       
        
            public string CustomerID { get; set; }
            public string CustomerName { get; set; }
            public Order[] Orders { get; set; }
        
    }
}
