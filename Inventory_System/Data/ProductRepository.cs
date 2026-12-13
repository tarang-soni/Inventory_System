using Inventory_System.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_System.Data
{
    public class ProductRepository
    {
        private const string ConnectionString = "Server=localhost;Database=ProductManagerDb;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            var productsById = new Dictionary<int, Product>();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            using (var command = new SqlCommand("SELECT ProductId, ProductCode,ProductName,Status FROM dbo.Products ORDER BY ProductCode", connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            ProductId = reader.GetInt32(0),
                            ProductCode = reader.GetString(1),
                            ProductName = reader.GetString(2),
                            Status = reader.GetString(3),
                        };
                        products.Add(product);
                        productsById[product.ProductId] = product;
                    }
                }
            }

            using (var command = new SqlCommand("SELECT ComponentId,ProductId,ComponentName,Quantity,UnitCost FROM dbo.Components ORDER BY ComponentId", connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var component = new ProductComponent
                        {
                            ComponentId = reader.GetInt32(0),
                            ProductId = reader.GetInt32(1),
                            ComponentName = reader.GetString(2),
                            Quantity = reader.GetInt32(3),
                            UnitCost = reader.GetDecimal(4)
                        };
                        productsById[component.ProductId].Components.Add(component);
                    }
                }
            }
            return products;
        }
        public int AddProduct(Product product)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "INSERT INTO dbo.Products(ProductCode,ProductName,Status) "+
                "VALUES (@code,@name,@status); "+ 
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                connection);
            command.Parameters.AddWithValue("@code", product.ProductCode);
            command.Parameters.AddWithValue("@name", product.ProductName);
            command.Parameters.AddWithValue("@status", product.Status);
            return (int)command.ExecuteScalar();
        }
        public int UpdateProduct(Product product)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE dbo.Products " +
                "SET ProductCode = @code, ProductName = @name, Status = @status " +
                "WHERE ProductId = @id",
                connection);
            command.Parameters.AddWithValue("@code", product.ProductCode);
            command.Parameters.AddWithValue("@name", product.ProductName);
            command.Parameters.AddWithValue("@status", product.Status);
            command.Parameters.AddWithValue("@id", product.ProductId);
            return (int)command.ExecuteNonQuery();
        }
        public int DeleteProduct(Product product)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "DELETE FROM dbo.Products WHERE ProductId = @id",
                connection);
            command.Parameters.AddWithValue("@id", product.ProductId);
            return (int)command.ExecuteNonQuery();
        }
        public int AddComponent(ProductComponent component)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "INSERT INTO dbo.Components(ProductId,ComponentName,Quantity,UnitCost) " +
                "VALUES (@productId,@name,@quantity,@unitcost); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                connection);
            command.Parameters.AddWithValue("@productId", component.ProductId);
            command.Parameters.AddWithValue("@name", component.ComponentName);
            command.Parameters.AddWithValue("@quantity", component.Quantity);
            command.Parameters.AddWithValue("@unitcost", component.UnitCost);
            return (int)command.ExecuteScalar();
        }
        public int UpdateComponent(ProductComponent component)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE dbo.Components " +
                "SET ComponentName = @name, Quantity = @quantity, UnitCost = @unitcost " +
                "WHERE ComponentId = @id",
                connection);
            command.Parameters.AddWithValue("@name", component.ComponentName);
            command.Parameters.AddWithValue("@quantity", component.Quantity);
            command.Parameters.AddWithValue("@unitcost", component.UnitCost);
            command.Parameters.AddWithValue("@id", component.ComponentId);
            return (int)command.ExecuteNonQuery();
        }
        public int DeleteComponent(ProductComponent component)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "DELETE FROM dbo.Components WHERE ComponentId = @id",
                connection);
            command.Parameters.AddWithValue("@id", component.ComponentId);
            return (int)command.ExecuteNonQuery();
        }
    }
}
