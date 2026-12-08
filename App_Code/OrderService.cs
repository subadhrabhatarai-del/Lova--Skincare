using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

public static class OrderService
{
    sealed class OrderLine
    {
        public int ProductId;
        public string Name;
        public decimal UnitPrice;
        public int Quantity;
    }

    public static int PlaceCodOrder(string email, string customerName, string phone, string address,
        string city, string state, string postalCode, Dictionary<int, int> cart)
    {
        customerName = (customerName ?? "").Trim();
        phone = (phone ?? "").Trim();
        address = (address ?? "").Trim();
        city = (city ?? "").Trim();
        state = (state ?? "").Trim();
        postalCode = (postalCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(email) || customerName.Length < 2 || customerName.Length > 100 ||
            !Regex.IsMatch(phone, @"^(?:\+91[- ]?)?[6-9]\d{9}$") || address.Length < 3 || address.Length > 500 ||
            city.Length == 0 || city.Length > 100 || state.Length == 0 || state.Length > 100 ||
            !Regex.IsMatch(postalCode, @"^\d{6}$"))
            throw new ArgumentException("Please check the delivery details and try again.");
        if (cart == null || cart.Count == 0) throw new InvalidOperationException("Your cart is empty.");
        foreach (KeyValuePair<int, int> item in cart)
            if (item.Key <= 0 || item.Value < 1 || item.Value > CartService.MaxQuantityPerProduct)
                throw new InvalidOperationException("Please review the quantities in your cart.");

        string connectionString = ConfigurationManager.ConnectionStrings["LovaConn"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int userId;
                    using (SqlCommand user = new SqlCommand(
                        "SELECT UserId FROM dbo.Users WHERE Email = @Email", connection, transaction))
                    {
                        user.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                        object id = user.ExecuteScalar();
                        if (id == null || id == DBNull.Value)
                            throw new InvalidOperationException("Please sign in to a customer account before placing an order.");
                        userId = Convert.ToInt32(id);
                    }

                    List<OrderLine> lines = new List<OrderLine>();
                    List<string> parameters = new List<string>();
                    using (SqlCommand products = new SqlCommand())
                    {
                        products.Connection = connection;
                        products.Transaction = transaction;
                        int index = 0;
                        foreach (KeyValuePair<int, int> item in cart)
                        {
                            string parameter = "@p" + index++;
                            parameters.Add(parameter);
                            products.Parameters.Add(parameter, SqlDbType.Int).Value = item.Key;
                        }
                        products.CommandText = "SELECT ProductId, Name, Price FROM dbo.Products WITH (UPDLOCK, HOLDLOCK) WHERE ProductId IN (" +
                            string.Join(",", parameters.ToArray()) + ")";
                        using (SqlDataReader reader = products.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productId = Convert.ToInt32(reader["ProductId"]);
                                int quantity;
                                if (!cart.TryGetValue(productId, out quantity)) continue;
                                lines.Add(new OrderLine
                                {
                                    ProductId = productId,
                                    Name = Convert.ToString(reader["Name"]),
                                    UnitPrice = Convert.ToDecimal(reader["Price"]),
                                    Quantity = quantity
                                });
                            }
                        }
                    }
                    if (lines.Count != cart.Count)
                        throw new InvalidOperationException("A product in your cart is no longer available. Please refresh your cart.");

                    decimal total = 0m;
                    foreach (OrderLine line in lines) total += line.UnitPrice * line.Quantity;
                    int orderId;
                    using (SqlCommand order = new SqlCommand(
                        "INSERT INTO dbo.Orders(UserId,CustomerName,Email,Phone,AddressLine,City,State,PostalCode,PaymentMethod,OrderStatus,TotalAmount) " +
                        "VALUES(@UserId,@Name,@Email,@Phone,@Address,@City,@State,@PostalCode,N'Cash on Delivery',N'Placed',@Total); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction))
                    {
                        order.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        order.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = customerName;
                        order.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                        order.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = phone;
                        order.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = address;
                        order.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = city;
                        order.Parameters.Add("@State", SqlDbType.NVarChar, 100).Value = state;
                        order.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value = postalCode;
                        order.Parameters.Add("@Total", SqlDbType.Decimal).Value = total;
                        order.Parameters["@Total"].Precision = 12;
                        order.Parameters["@Total"].Scale = 2;
                        orderId = Convert.ToInt32(order.ExecuteScalar());
                    }

                    foreach (OrderLine line in lines)
                    {
                        using (SqlCommand item = new SqlCommand(
                            "INSERT INTO dbo.OrderItems(OrderId,ProductId,ProductName,UnitPrice,Quantity,LineTotal) " +
                            "VALUES(@OrderId,@ProductId,@Name,@Price,@Quantity,@LineTotal)", connection, transaction))
                        {
                            item.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            item.Parameters.Add("@ProductId", SqlDbType.Int).Value = line.ProductId;
                            item.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = line.Name;
                            item.Parameters.Add("@Price", SqlDbType.Decimal).Value = line.UnitPrice;
                            item.Parameters["@Price"].Precision = 10;
                            item.Parameters["@Price"].Scale = 2;
                            item.Parameters.Add("@Quantity", SqlDbType.Int).Value = line.Quantity;
                            item.Parameters.Add("@LineTotal", SqlDbType.Decimal).Value = line.UnitPrice * line.Quantity;
                            item.Parameters["@LineTotal"].Precision = 12;
                            item.Parameters["@LineTotal"].Scale = 2;
                            item.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return orderId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
