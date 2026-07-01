using MiniShop.Database;
using MiniShop.Models;
using System.Collections.Generic;
using System.Data.SQLite;

namespace MiniShop.Services
{
    public class ProductService
    {
        public List<Product> GetProducts()
        {
            var products = new List<Product>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Products ORDER BY Id DESC";
                var cmd = new SQLiteCommand(sql, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = int.Parse(reader["Id"].ToString()),
                        Name = reader["Name"].ToString(),
                        Price = decimal.Parse(reader["Price"].ToString()),
                        Stock = int.Parse(reader["Stock"].ToString())
                    });
                }
            }

            return products;
        }

        public void AddProduct(Product product)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO Products (Name, Price, Stock) VALUES (@Name, @Price, @Stock)";
                var cmd = new SQLiteCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(Product product)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = "UPDATE Products SET Name=@Name, Price=@Price, Stock=@Stock WHERE Id=@Id";
                var cmd = new SQLiteCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);
                cmd.Parameters.AddWithValue("@Id", product.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Products WHERE Id=@Id";
                var cmd = new SQLiteCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Product> SearchProducts(string keyword)
        {
            var products = new List<Product>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Products WHERE Name LIKE @Keyword ORDER BY Id DESC";

                var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = int.Parse(reader["Id"].ToString()),
                        Name = reader["Name"].ToString(),
                        Price = decimal.Parse(reader["Price"].ToString()),
                        Stock = int.Parse(reader["Stock"].ToString())
                    });
                }
            }

            return products;
        }


    }
}