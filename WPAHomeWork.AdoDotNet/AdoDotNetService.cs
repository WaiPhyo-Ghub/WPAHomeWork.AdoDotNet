using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPAHomeWork.AdoDotNet
{
    public class AdoDotNetService
    {
        public SqlConnectionStringBuilder stringBuilder = new SqlConnectionStringBuilder
        {
            DataSource = ".", //Server name
            InitialCatalog = "Wai_db", //Database name
            UserID = "sa", //User name
            Password = "sasa@123", //Password
            TrustServerCertificate = true
        };
        public void Read()
        {
            SqlConnection connection = new SqlConnection(stringBuilder.ConnectionString);

            connection.Open();

            string query = @"SELECT [ID]
                              ,[CusName]
                              ,[FatherName]
                              ,[DateOfBirth]
                              ,[PhoneNumber]
                              ,[DeleteFlag]
                         FROM [dbo].[Customer]";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Print column headers
            foreach (DataColumn column in dataTable.Columns)
            {
                Console.Write($"{column.ColumnName,-10}");
            }
            Console.WriteLine();

            // Print each row
            foreach (DataRow row in dataTable.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write($"{item,-10}");
                }
                Console.WriteLine();
            }
            connection.Close();
        }
        public void Create()
        {
            SqlConnection connection = new SqlConnection(stringBuilder.ConnectionString);
            connection.Open();
            string query = @"INSERT INTO [dbo].[Customer]
           ([CusName]
           ,[FatherName]
           ,[DateOfBirth]
           ,[PhoneNumber]
           ,[DeleteFlag])
     VALUES
           ( 'Hello',
             'Testing',
			 2005-01-31,
			 '095199887',
			 0)";
            SqlCommand command = new SqlCommand(query, connection);
            int result = command.ExecuteNonQuery();
            Console.WriteLine($"{result} row(s) inserted");

            connection.Close();
            Console.ReadLine();
        }
        public void Update()
        {
            SqlConnection connection = new SqlConnection(stringBuilder.ConnectionString);
            connection.Open();
            string query = @"UPDATE [dbo].[Customer]
            SET [CusName] = 'Hola'
            ,[FatherName] = 'Kumusta'
      
             WHERE ID = 9";
            SqlCommand command = new SqlCommand(query, connection);
            int result = command.ExecuteNonQuery();
            Console.WriteLine("{0} row(s) updated", result);
            connection.Close();
        }

        public void Delete()
        {
            SqlConnection connection = new SqlConnection(stringBuilder.ConnectionString);
            connection.Open();
            string query = @"UPDATE [dbo].[Customer]
            SET [DeleteFlag] = 1
            WHERE ID = 9";
            SqlCommand command = new SqlCommand(query, connection);
            int result = command.ExecuteNonQuery();
            Console.WriteLine("{0} row(s) deleted", result);
            connection.Close();
        }
    }
    }


