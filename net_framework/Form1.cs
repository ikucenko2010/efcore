using System;
using System.Data;
using System.Data.SqlClient;

public class SalesGenerator
{
    public void GenerateSales(int recordsCount)
    {
        string connectionString = "Data Source=.;Initial Catalog=YourDatabase;Integrated Security=True;";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlTransaction transaction = conn.BeginTransaction())
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Sales (ProductId, Quantity, SaleDate) VALUES (@ProductId, @Quantity, @SaleDate)",
                        conn, transaction))
                    {
                        cmd.Parameters.Add("@ProductId", SqlDbType.Int);
                        cmd.Parameters.Add("@Quantity", SqlDbType.Int);
                        cmd.Parameters.Add("@SaleDate", SqlDbType.DateTime);

                        Random rnd = new Random();
                        for (int i = 0; i < recordsCount; i++)
                        {
                            cmd.Parameters["@ProductId"].Value = rnd.Next(1, 100);
                            cmd.Parameters["@Quantity"].Value = rnd.Next(1, 10);
                            cmd.Parameters["@SaleDate"].Value = DateTime.Now.AddDays(-rnd.Next(0, 365));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Sales", conn))
            {
                int totalSales = (int)countCmd.ExecuteScalar();
                Console.WriteLine($"- Команди виконано успішно, загальна кількість продажів: {totalSales}");
            }
        }
    }
}