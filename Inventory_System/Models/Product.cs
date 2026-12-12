using Inventory_System.Helpers;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Inventory_System.Models
{
    public class Product : ObservableObject
    {
        private int productId;
        public int ProductId
        {
            get => productId;
            set => SetProperty(ref productId, value);
        }
        private string productCode = "";

        public string ProductCode
        {
            get => productCode;
            set => SetProperty(ref productCode, value);
        }

        private string productName = "";

        public string ProductName
        {
            get => productName;
            set => SetProperty(ref productName, value);
        }
        private string status = "Active";

        public string Status 
        {
            get => status;
            set => SetProperty(ref status, value);
        }

        public ObservableCollection<ProductComponent> Components { get; } = new ObservableCollection<ProductComponent>();

        public decimal TotalComponentCost => Components.Sum(c => c.TotalCost);

        public Product()
        {
            Components.CollectionChanged += Components_CollectionChanged;
        }

        private void Components_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if(e.NewItems!=null)
            {
                foreach (ProductComponent component in Components)
                {
                    component.PropertyChanged += Component_PropertyChanged;
                }
            }
            if (e.OldItems != null)
            {
                foreach (ProductComponent component in Components)
                {
                    component.PropertyChanged -= Component_PropertyChanged;
                }
            }
            OnPropertyChanged(nameof(TotalComponentCost));
        }
        private void Component_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProductComponent.TotalCost))
            {
                OnPropertyChanged(nameof(TotalComponentCost));
            }
        }
    }
}
