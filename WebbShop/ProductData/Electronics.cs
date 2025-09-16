using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebbShop.ProductData
{
    public class Electronics : Product
    {
        public int WarrantyYears;


        public override string ProductInformation()
        {
            return $"The product {Name} was made by {Brand}. The price is {Price}";
        }
    }
}
