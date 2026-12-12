using Inventory_System.Helpers;
using Inventory_System.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics.Eventing.Reader;

namespace Inventory_System.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Product> Products {get; } = new ObservableCollection<Product>();

        public List<string> Statuses { get; } = new List<string> { "Active", "Inactive" };

        public ObservableCollection<Product> FilteredProducts { get; } = new ObservableCollection<Product>();
        public List<string> FilterStatuses { get; } = new List<string> { "All", "Active", "Inactive" };

        private string searchText = "";
        public string SearchText
        {
            get => searchText;
            set
            {
                if(SetProperty(ref searchText,value))
                {
                    ApplyFilter();
                }
            }
        }
        private string filteredStatus = "All";
        public string FilteredStatus
        {
            get => filteredStatus;
            set
            {
                if (SetProperty(ref filteredStatus, value))
                {
                    ApplyFilter();
                }
            }
        }



        private string newCode = "";
        public string NewCode
        {
            get => newCode;
            set => SetProperty(ref newCode, value);
        }
        private string newName = "";
        public string NewName
        {
            get => newName;
            set => SetProperty(ref newName, value);
        }
        private string newStatus = "Active";
        public string NewStatus
        {
            get => newStatus;
            set => SetProperty(ref newStatus, value);
        }

        private Product? selectedProduct;
        public Product? SelectedProduct
        {
            get => selectedProduct;
            set
            {

                if(SetProperty(ref selectedProduct, value))
                {
                    SelectedComponent = null;
                    ClearComponentForm();
                    UpdateProductCommand.RaiseCanExecuteChanged();
                    DeleteProductCommand.RaiseCanExecuteChanged();
                    AddComponentCommand.RaiseCanExecuteChanged();

                    if (selectedProduct != null)
                    {
                        LoadProductIntoForm(selectedProduct);
                    }
                }

            }
        }
        
        public RelayCommand AddProductCommand { get; }
        public RelayCommand UpdateProductCommand { get; }
        public RelayCommand DeleteProductCommand { get; }
        public RelayCommand ClearProductFormCommand { get; }

        public Func<string, bool>? ConfirmAction { get; set; }

        private string errorMessage = "";
        public string ErrorMessage
        {
            get => errorMessage;
            set => SetProperty(ref errorMessage, value);
        }
        //----------------Component Props-----------------

        private ProductComponent? selectedComponent;
        public ProductComponent? SelectedComponent
        {
            get => selectedComponent;
            set
            {

                if (SetProperty(ref selectedComponent, value))
                {
                    UpdateComponentCommand.RaiseCanExecuteChanged();
                    DeleteComponentCommand.RaiseCanExecuteChanged();

                    if (selectedComponent != null)
                    {
                        LoadComponentIntoForm(selectedComponent);
                    }
                }

            }
        }

        private string newComponentName = "";
        public string NewComponentName
        {
            get => newComponentName;
            set => SetProperty(ref newComponentName, value);
        }
        private string newQuantity = "";
        public string NewQuantity
        {
            get => newQuantity;
            set => SetProperty(ref newQuantity, value);
        }
        private string newUnitCost = "";
        public string NewUnitCost
        {
            get => newUnitCost;
            set => SetProperty(ref newUnitCost, value);
        }
        private string componentErrorMessage = "";
        public string ComponentErrorMessage
        {
            get => componentErrorMessage;
            set => SetProperty(ref componentErrorMessage, value);
        }
        public RelayCommand AddComponentCommand { get; }
        public RelayCommand UpdateComponentCommand { get; }
        public RelayCommand DeleteComponentCommand { get; }
        public RelayCommand ClearComponentFormCommand { get; }



        //sample data
        public MainViewModel()
        {
            AddProductCommand = new RelayCommand(AddProduct);
            UpdateProductCommand = new RelayCommand(UpdateProduct,()=>SelectedProduct!=null);
            DeleteProductCommand = new RelayCommand(DeleteProduct,()=>SelectedProduct!=null);
            ClearProductFormCommand = new RelayCommand(() =>
            {
                SelectedProduct = null;
                ClearProductForm();
            });

            AddComponentCommand = new RelayCommand(AddComponent, () => SelectedProduct != null);
            UpdateComponentCommand = new RelayCommand(UpdateComponent, () => SelectedComponent != null);
            DeleteComponentCommand = new RelayCommand(DeleteComponent, () => SelectedComponent != null);
            ClearComponentFormCommand = new RelayCommand(() =>
            {
                SelectedComponent = null;
                ClearComponentForm();
            });
            var bp = new Product { ProductId = 1, ProductCode = "P001", ProductName = "BP Monitor", Status = "Active" };
            bp.Components.Add(new ProductComponent { ComponentId = 1, ProductId = 1, ComponentName = "Pressure Sensor", Quantity = 1, UnitCost = 850m });
            bp.Components.Add(new ProductComponent { ComponentId = 2, ProductId = 1, ComponentName = "Cuff", Quantity = 1, UnitCost = 400m });
            bp.Components.Add(new ProductComponent { ComponentId = 3, ProductId = 1, ComponentName = "LCD Display", Quantity = 1, UnitCost = 300m });
            Products.Add(bp);

            var thermo = new Product { ProductId = 2, ProductCode = "P002", ProductName = "Thermometer", Status = "Inactive" };
            thermo.Components.Add(new ProductComponent { ComponentId = 4, ProductId = 2, ComponentName = "Temperature Probe", Quantity = 1, UnitCost = 120m });
            thermo.Components.Add(new ProductComponent { ComponentId = 5, ProductId = 2, ComponentName = "Battery", Quantity = 2, UnitCost = 25m });
            Products.Add(thermo);
            ApplyFilter();
        }

        private void AddComponent()
        {
            if (SelectedProduct == null) return;
            string? error = ValidateComponentForm(out int quantity, out decimal unitCost);
            if (error != null)
            {
                ComponentErrorMessage = error;
                return;
            }
            int newId = Products.SelectMany(p => p.Components).Select(p => p.ComponentId).DefaultIfEmpty(0).Max() + 1;

            SelectedProduct.Components.Add(new ProductComponent
            {
                ComponentId = newId,
                ComponentName = NewComponentName.Trim(),
                ProductId = SelectedProduct.ProductId,
                Quantity = quantity,
                UnitCost = unitCost
            });
            ClearComponentForm();
        }
        private void UpdateComponent()
        {
            if (SelectedComponent == null) return;
            string? error = ValidateComponentForm(out int quantity, out decimal unitCost);
            if (error != null)
            {
                ComponentErrorMessage = error;
                return;
            }
            
            SelectedComponent.ComponentName = NewComponentName.Trim();
            SelectedComponent.Quantity = quantity;
            SelectedComponent.UnitCost = unitCost;
            ComponentErrorMessage = "";
        }
        private void DeleteComponent()
        {
            if (SelectedProduct==null||SelectedComponent == null) return;

            string message = $"Delete component '{SelectedComponent.ComponentName}'?";
            if(ConfirmAction!=null && !ConfirmAction(message))
            {
                return;
            } 

            SelectedProduct.Components.Remove(SelectedComponent);

            SelectedComponent = null;
            ClearComponentForm();
            

        }
        private void AddProduct()
        {
            string? error = ValidateProductForm(null);
            if (error!=null)
            {
                ErrorMessage = error;
                return;
            }
            int newId = Products.Count == 0 ? 1 : Products.Max(p => p.ProductId) + 1;

            Products.Add(new Product
            {
                ProductId = newId,
                ProductCode = NewCode.Trim(),
                ProductName = NewName.Trim(),
                Status = NewStatus
            });
            
            ApplyFilter();
            ClearProductForm();
        }
        private void UpdateProduct()
        {
            if(SelectedProduct == null)
            {
                return;
            }
            string? error = ValidateProductForm(SelectedProduct);
            if (error != null)
            {
                ErrorMessage = error;
                return;
            }
            SelectedProduct.ProductCode = NewCode.Trim();
            SelectedProduct.ProductName = NewName.Trim();
            SelectedProduct.Status = NewStatus;
            ErrorMessage = "";
            ApplyFilter();
        }
        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                return;
            }
            string message = $"Delete product '{SelectedProduct.ProductCode}' and all its components?";
            if (ConfirmAction != null && !ConfirmAction(message))
            {
                return;
            }
            Products.Remove(SelectedProduct);
            ApplyFilter();
            ClearProductForm();
        }

        private void ApplyFilter()
        {
            IEnumerable<Product> query = Products;
            if(!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(p=> 
                    p.ProductCode.Contains(SearchText,StringComparison.OrdinalIgnoreCase) ||
                    p.ProductName.Contains(SearchText,StringComparison.OrdinalIgnoreCase));
            }
            if(FilteredStatus!="All")
            {
                query = query.Where(p => p.Status == FilteredStatus);
            }
            query = query.OrderBy(p => p.ProductCode);

            Product? previouslySelected = SelectedProduct;

            FilteredProducts.Clear();
            foreach (Product p in query)         
                FilteredProducts.Add(p);

            if (previouslySelected != null && FilteredProducts.Contains(previouslySelected))
                SelectedProduct = previouslySelected;

        }
        private string? ValidateProductForm(Product? productBeingEdited)
        {
            if(string.IsNullOrWhiteSpace(NewCode))
            {
                return "Product Code is required";
            }
            if (string.IsNullOrWhiteSpace(NewName))
            {
                return "Product Name is required";    
            }
            bool codeTaken = Products.Any(p => p != productBeingEdited &&
            p.ProductCode.Equals(NewCode.Trim(), StringComparison.OrdinalIgnoreCase));
            if (codeTaken)
            {
                return $"Product Code '{NewCode.Trim()}' already exists.";
            }
            return null;

        }
        private string? ValidateComponentForm(out int quantity,out decimal unitCost)
        {
            quantity = 0;
            unitCost = 0m;

            if(string.IsNullOrWhiteSpace(NewComponentName))
            {
                return "Component Name is required";
            }
            if(!int.TryParse(NewQuantity, out quantity)||quantity<=0)
            {
                return "Quantity must be a whole number greater than 0.";
            }
            if (!decimal.TryParse(NewUnitCost, out unitCost) || unitCost < 0)
            {
                return "Unit Cost must be a valid number (0 or more).";
            }
            return null;
        }
        private void LoadProductIntoForm(Product product)
        {
            NewCode = product.ProductCode;
            NewName = product.ProductName;
            NewStatus = product.Status;
            ErrorMessage = "";
        }
        private void ClearProductForm()
        {
            NewCode = "";
            NewName = "";
            NewStatus = "Active";
            ErrorMessage = "";
        }
        private void LoadComponentIntoForm(ProductComponent component)
        {
            NewComponentName = component.ComponentName;
            NewQuantity = component.Quantity.ToString();
            NewUnitCost = component.UnitCost.ToString();
            ComponentErrorMessage = "";
        }
        private void ClearComponentForm()
        {
            NewComponentName = "";
            NewQuantity = "";
            NewUnitCost = "";
            ComponentErrorMessage = "";
        }
    }
}
