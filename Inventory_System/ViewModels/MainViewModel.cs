using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System;
using Inventory_System.Data;
using Inventory_System.Helpers;
using Inventory_System.Models;
using System.Windows.Threading;

namespace Inventory_System.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly DispatcherTimer refreshTimer = new DispatcherTimer();
        private readonly ProductRepository repository = new ProductRepository();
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
        public RelayCommand RefreshCommand { get; }

        public Func<string, bool>? ConfirmAction { get; set; }

        public event EventHandler<ProductsRefreshedEventArgs>? ProductsRefreshed;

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
            RefreshCommand = new RelayCommand(RefreshProducts);
            LoadProducts();

            refreshTimer.Interval = TimeSpan.FromMinutes(2);
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            if (HasUnsavedEdits()) return;
            RefreshProducts();
        }

        private void RefreshProducts()
        {
            int? selectedProductId = SelectedProduct?.ProductId;
            int? selectedComponentId = SelectedComponent?.ComponentId;

            LoadProducts();
            if (selectedProductId != null)
            {
                SelectedProduct = FilteredProducts.FirstOrDefault(x => x.ProductId == selectedProductId);
            }
            if (selectedComponentId != null && SelectedProduct!=null)
            {
                SelectedComponent = SelectedProduct.Components.FirstOrDefault(c=>c.ComponentId == selectedComponentId);
            }
        }
        private bool HasUnsavedEdits()
        {
            bool productFormChanged = SelectedProduct == null? NewCode!="" || NewName!="" 
                : NewCode!=SelectedProduct.ProductCode || NewName !=SelectedProduct.ProductName || NewStatus !=SelectedProduct.Status;
            bool componentFormChanged = SelectedComponent == null? NewComponentName !="" || NewQuantity!=""||NewUnitCost!="" 
                : NewComponentName !=SelectedComponent.ComponentName || NewQuantity != SelectedComponent.Quantity.ToString() || NewUnitCost !=SelectedComponent.UnitCost.ToString();

            return productFormChanged || componentFormChanged;
        }
        private void LoadProducts()
        {
            try
            {
                List<Product> products = repository.GetAllProducts();
                Products.Clear();
                foreach (var product in products)
                {
                    Products.Add(product);
                }
                ErrorMessage = "";
                ProductsRefreshed?.Invoke(this, new ProductsRefreshedEventArgs(Products.Count, DateTime.Now));
            }
            catch (Exception ex)
            {
                ErrorMessage = "Could not load products from the database: " + GetDatabaseErrorMessage(ex);
            }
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

            var component = new ProductComponent
            {
                ComponentName = NewComponentName.Trim(),
                ProductId = SelectedProduct.ProductId,
                Quantity = quantity,
                UnitCost = unitCost
            };
            try
            {
                component.ComponentId = repository.AddComponent(component);
            }
            catch (Exception ex)
            {
                ComponentErrorMessage = "Could not save the component: " + GetDatabaseErrorMessage(ex);
            }
            SelectedProduct.Components.Add(component);
            ComponentErrorMessage = "";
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
            var updated = new ProductComponent
            {
                ComponentId = SelectedComponent.ComponentId,
                ProductId = SelectedComponent.ProductId,
                ComponentName = NewComponentName.Trim(),
                Quantity = quantity,
                UnitCost = unitCost
            };
            try
            {
                repository.UpdateComponent(updated);
            }
            catch (Exception ex)
            {
                ComponentErrorMessage = "Could not update the component: " + GetDatabaseErrorMessage(ex);
                return;
            }
            SelectedComponent.ComponentName = updated.ComponentName;
            SelectedComponent.Quantity = updated.Quantity;
            SelectedComponent.UnitCost = updated.UnitCost;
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
            try
            {
                repository.DeleteComponent(SelectedComponent);
            }
            catch (Exception ex)
            {
                ComponentErrorMessage = "Could not delete the component: " + GetDatabaseErrorMessage(ex);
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

            var product = new Product
            {
                ProductCode = NewCode.Trim(),
                ProductName = NewName.Trim(),
                Status = NewStatus
            };
            try
            {
                product.ProductId = repository.AddProduct(product);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Could not save the product: " + GetDatabaseErrorMessage(ex);
                return;
            }

            Products.Add(product);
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
            var updated = new Product
            {
                ProductId = SelectedProduct.ProductId,
                ProductCode = NewCode.Trim(),
                ProductName = NewName.Trim(),
                Status = NewStatus
            };
            try
            {
                repository.UpdateProduct(updated);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Could not update the product: " + GetDatabaseErrorMessage(ex);
                return;
            }

            SelectedProduct.ProductCode = updated.ProductCode;
            SelectedProduct.ProductName = updated.ProductName;
            SelectedProduct.Status = updated.Status;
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
            try
            {
                repository.DeleteProduct(SelectedProduct);
            }
            catch(Exception ex)
            {
                ErrorMessage = "Could not delete the product: " + GetDatabaseErrorMessage(ex);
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
                query = query.Where(p => p.Status.Equals(FilteredStatus,StringComparison.OrdinalIgnoreCase));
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
        private static string GetDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    return "This product code already exists in the database.";

                if (sqlEx.Number == 547)
                    return "The change breaks a database rule. The product may have been deleted by someone else.";

                return "Cannot reach the database. Check that SQL Server is running.";
            }

            return "Unexpected error: " + ex.Message;
        }
    }
}
