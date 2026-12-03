using System.Data;
using Microsoft.Data.SqlClient;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Data
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is missing.");
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("DefaultConnection is missing.");
            }
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var products = new List<Product>();
            await using var con = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "SELECT Id, Title, description, image, price, quantity, status FROM dbo.products ORDER BY Id DESC", con);

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            await using var con = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "SELECT Id, Title, description, image, price, quantity, status FROM dbo.products WHERE Id = @Id", con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }
            return MapProduct(reader);
        }

        public async Task<int> CreateAsync(Product product)
        {
            await using var con = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                @"INSERT INTO dbo.products (Title, description, image, price, quantity, status)
                  OUTPUT INSERTED.Id
                  VALUES (@Title, @Description, @Image, @Price, @Quantity, @Status)", con);

            AddProductParameters(cmd, product);
            await con.OpenAsync();
            object? result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            await using var con = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                @"UPDATE dbo.products
                  SET Title = @Title,
                      description = @Description,
                      image = @Image,
                      price = @Price,
                      quantity = @Quantity,
                      status = @Status
                  WHERE Id = @Id", con);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;
            AddProductParameters(cmd, product);

            await con.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var con = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("DELETE FROM dbo.products WHERE Id = @Id", con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await con.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        private static void AddProductParameters(SqlCommand cmd, Product product)
        {
            cmd.Parameters.Add("@Title", SqlDbType.VarChar, 50).Value = product.Title;
            cmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = product.description;
            cmd.Parameters.Add("@Image", SqlDbType.VarChar, 255).Value = product.image;
            cmd.Parameters.Add("@Price", SqlDbType.Int).Value = product.price;
            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = product.quantity;
            cmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = product.status;
        }

        private static Product MapProduct(SqlDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            description = reader.GetString(2),
            image = reader.GetString(3),
            price = reader.GetInt32(4),
            quantity = reader.GetInt32(5),
            status = reader.GetString(6)
        };
    }
}
