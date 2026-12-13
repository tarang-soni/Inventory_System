using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_System.ViewModels
{
    public class ProductsRefreshedEventArgs : EventArgs
    {
        public int ProductCount { get; }
        public DateTime RefreshedAt { get; }

        public ProductsRefreshedEventArgs(int productCount,DateTime refreshedAt)
        {
            ProductCount = productCount;
            RefreshedAt = refreshedAt;
        }
    }
}
