using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace BankBE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
           
           

            // Step 1: Add CORS services
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Step 2: Enable CORS
            app.UseCors();

            app.MapGet("/", () => GetAllAccounts());

            app.Run();
        }

        public static List<object> GetAllAccounts() {
        
            String conecctionString = "Server=(localdb)\\MSSQLLocalDB;Database=BankDB;Trusted_Connection=True;";

            SqlConnection connectiom = new SqlConnection(conecctionString);

            connectiom.Open();

            String query = "SELECT * FROM Accounts";


            SqlCommand command = new SqlCommand(query, connectiom);

            SqlDataReader reader = command.ExecuteReader();

            var accounts = new List<object>();

            while (reader.Read())
            {
                var account = new
                {
                    id = reader.GetInt32(0),
                    accountHolder = reader.GetString(1),
                    balance = reader.GetDecimal(2)
                };

                accounts.Add(account);
            }

            reader.Close();
            return accounts;

        }
    }
}
