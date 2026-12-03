using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ComfortProducts.Models;

namespace ComfortProducts
{
    public static class ProductRepository
    {
        public static List<ProductListItem> GetProductList()
        {
            Dictionary<int, List<double>> timesByProduct = GetProductionTimes();
            var products = new List<ProductListItem>();
            const string sql =
                "SELECT p.ID, pt.Title AS TypeTitle, p.Title, p.Article, p.MinPartnerCost, mt.Title AS MaterialTitle " +
                "FROM Product p " +
                "JOIN ProductType pt ON pt.ID = p.ProductTypeID " +
                "JOIN MaterialType mt ON mt.ID = p.MaterialTypeID " +
                "ORDER BY p.Title";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["ID"]);
                        List<double> times;
                        if (!timesByProduct.TryGetValue(productId, out times))
                        {
                            times = new List<double>();
                        }
                        var item = new ProductListItem();
                        item.Id = productId;
                        item.TypeTitle = Convert.ToString(reader["TypeTitle"]);
                        item.Title = Convert.ToString(reader["Title"]);
                        item.Article = Convert.ToString(reader["Article"]);
                        item.MinPartnerCost = Convert.ToDecimal(reader["MinPartnerCost"]);
                        item.MaterialTitle = Convert.ToString(reader["MaterialTitle"]);
                        item.ProductionHours = ProductionTimeCalculator.CalculateTotalHours(times);
                        products.Add(item);
                    }
                }
            }
            return products;
        }

        private static Dictionary<int, List<double>> GetProductionTimes()
        {
            var result = new Dictionary<int, List<double>>();
            const string sql = "SELECT ProductID, ProductionTime FROM ProductWorkshop";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["ProductID"]);
                        double time = Convert.ToDouble(reader["ProductionTime"]);
                        if (!result.ContainsKey(productId))
                        {
                            result[productId] = new List<double>();
                        }
                        result[productId].Add(time);
                    }
                }
            }
            return result;
        }

        public static Product GetProductById(int productId)
        {
            const string sql =
                "SELECT ID, Article, Title, ProductTypeID, MaterialTypeID, MinPartnerCost " +
                "FROM Product WHERE ID = @Id";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", productId);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    var product = new Product();
                    product.Id = Convert.ToInt32(reader["ID"]);
                    product.Article = Convert.ToString(reader["Article"]);
                    product.Title = Convert.ToString(reader["Title"]);
                    product.ProductTypeId = Convert.ToInt32(reader["ProductTypeID"]);
                    product.MaterialTypeId = Convert.ToInt32(reader["MaterialTypeID"]);
                    product.MinPartnerCost = Convert.ToDecimal(reader["MinPartnerCost"]);
                    return product;
                }
            }
        }

        public static void InsertProduct(Product product)
        {
            const string sql =
                "INSERT INTO Product (Article, Title, ProductTypeID, MaterialTypeID, MinPartnerCost, Param1, Param2) " +
                "VALUES (@Article, @Title, @ProductTypeID, @MaterialTypeID, @MinPartnerCost, 1, 1)";
            ExecuteProductCommand(sql, product);
        }

        public static void UpdateProduct(Product product)
        {
            const string sql =
                "UPDATE Product SET Article = @Article, Title = @Title, ProductTypeID = @ProductTypeID, " +
                "MaterialTypeID = @MaterialTypeID, MinPartnerCost = @MinPartnerCost WHERE ID = @Id";
            ExecuteProductCommand(sql, product);
        }

        private static void ExecuteProductCommand(string sql, Product product)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@Article", product.Article);
                command.Parameters.AddWithValue("@Title", product.Title);
                command.Parameters.AddWithValue("@ProductTypeID", product.ProductTypeId);
                command.Parameters.AddWithValue("@MaterialTypeID", product.MaterialTypeId);
                SqlParameter costParameter = command.Parameters.Add("@MinPartnerCost", SqlDbType.Decimal);
                costParameter.Precision = 12;
                costParameter.Scale = 2;
                costParameter.Value = product.MinPartnerCost;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static List<LookupItem> GetProductTypes()
        {
            return GetLookup("SELECT ID, Title FROM ProductType ORDER BY Title");
        }

        public static List<LookupItem> GetMaterialTypes()
        {
            return GetLookup("SELECT ID, Title FROM MaterialType ORDER BY Title");
        }

        private static List<LookupItem> GetLookup(string sql)
        {
            var items = new List<LookupItem>();
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new LookupItem();
                        item.Id = Convert.ToInt32(reader["ID"]);
                        item.Title = Convert.ToString(reader["Title"]);
                        items.Add(item);
                    }
                }
            }

            return items;
        }

        public static List<WorkshopListItem> GetWorkshopsOfProduct(int productId)
        {
            var workshops = new List<WorkshopListItem>();

            const string sql =
                "SELECT w.Title, w.WorkerCount, pw.ProductionTime " +
                "FROM ProductWorkshop pw " +
                "JOIN Workshop w ON w.ID = pw.WorkshopID " +
                "WHERE pw.ProductID = @ProductId " +
                "ORDER BY w.ID";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ProductId", productId);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new WorkshopListItem();
                        item.WorkshopTitle = Convert.ToString(reader["Title"]);
                        item.WorkerCount = Convert.ToInt32(reader["WorkerCount"]);
                        item.ProductionTime = Convert.ToDouble(reader["ProductionTime"]);
                        workshops.Add(item);
                    }
                }
            }

            return workshops;
        }

        public static double? GetProductTypeCoefficient(int productTypeId)
        {
            return GetSingleDouble("SELECT Coefficient FROM ProductType WHERE ID = @Id", productTypeId);
        }

        public static double? GetMaterialLossPercentage(int materialTypeId)
        {
            return GetSingleDouble("SELECT LossPercentage FROM MaterialType WHERE ID = @Id", materialTypeId);
        }

        private static double? GetSingleDouble(string sql, int id)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    return null;
                }
                return Convert.ToDouble(result);
            }
        }
    }
}
