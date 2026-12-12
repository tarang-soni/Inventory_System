using Inventory_System.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_System.Models
{
    //will have componentId,productId,componentName,quantity,unitCost and totalcost
    public class ProductComponent : ObservableObject
    {
        private int componentId;
        public int ComponentId
        {
            get => componentId;
            set => SetProperty(ref componentId, value);
        }
        private int productId;
        public int ProductId
        {
            get => productId;
            set => SetProperty(ref productId, value);
        }
        private string componentName="";
        public string ComponentName
        {
            get => componentName;
            set => SetProperty(ref componentName, value);
        }
        private int quantity;
        public int Quantity
        {
            get => quantity;
            set
            {
                if (SetProperty(ref quantity, value))
                {
                    OnPropertyChanged(nameof(TotalCost));
                }
            }
        }
        private decimal unitCost;
        public decimal UnitCost
        {
            get => unitCost;
            set
            {
                if(SetProperty(ref unitCost, value))
                {
                    OnPropertyChanged(nameof(TotalCost));
                }
            }
        }
        public decimal TotalCost => Quantity * UnitCost;
    }
}
