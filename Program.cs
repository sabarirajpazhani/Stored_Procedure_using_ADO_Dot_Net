using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoredProcedure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the ID : ");
            string id = Console.ReadLine();

            string ConnectionLink = "Data Source=BSD-SABARIP01\\SQLEXPRESS;Initial Catalog=Connections;Integrated Security=SSPI";

            using (SqlConnection conn = new SqlConnection(ConnectionLink))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("GetByID", conn);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserID", id);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"|  {reader["Id"].ToString()}  |  {reader["UserName"].ToString()}  |  {reader["UserEmail"].ToString()}  |  {reader["UserPassword"].ToString()}  |");
                }
            }

        }
    }
}



