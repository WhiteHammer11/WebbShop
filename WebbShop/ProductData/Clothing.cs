using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebbShop.ProductData
{
    public class Clothing : Product
    {
        public string Size;

        public override string ProductInformation()
        {
            return $"The {Name} was made by {Brand}. The price is {Price}";
        }
    }
}
