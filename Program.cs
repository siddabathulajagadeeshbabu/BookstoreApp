using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BookStoreApp
{
    class Program
    {
        // 🔑 Change this to your SQL Server connection string
        private static string connectionString =
           "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreDB;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=True;Trust Server Certificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0";

        static void Main(string[] args)
        {
            Console.WriteLine("📚 Bookstore Management Application");
            Console.WriteLine("1. Add Book\n2. View Books\n3. Update Book\n4. Delete Book\n5. View Books (DataAdapter)\n0. Exit");

            while (true)
            {
                Console.Write("\nEnter choice: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: AddBook(); break;
                    case 2: GetBooksUsingReader(); break;
                    case 3: UpdateBook(); break;
                    case 4: DeleteBook(); break;
                    case 5: GetBooksUsingDataAdapter(); break;
                    case 0: return;
                    default: Console.WriteLine("❌ Invalid choice!"); break;
                }
            }
        }

        // 1️⃣ Insert book using stored procedure
        static void AddBook()
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Author: ");
            string author = Console.ReadLine();
            Console.Write("Enter Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Author", author);
                cmd.Parameters.AddWithValue("@Price", price);

                conn.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Book added successfully!");
            }
        }

        // 2️⃣ Read books using SqlDataReader (Connected Mode)
        static void GetBooksUsingReader()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books", conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                Console.WriteLine("\n📖 Book List (DataReader):");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]} - {reader["Title"]} by {reader["Author"]} - ₹{reader["Price"]}");
                }
            }
        }

        // 3️⃣ Update book using stored procedure
        static void UpdateBook()
        {
            Console.Write("Enter Book Id: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter New Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter New Author: ");
            string author = Console.ReadLine();
            Console.Write("Enter New Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Author", author);
                cmd.Parameters.AddWithValue("@Price", price);

                conn.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Book updated successfully!");
            }
        }

        // 4️⃣ Delete book using stored procedure
        static void DeleteBook()
        {
            Console.Write("Enter Book Id: ");
            int id = int.Parse(Console.ReadLine());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Book deleted successfully!");
            }
        }

        // 5️⃣ Retrieve books using DataAdapter + DataSet (Disconnected Mode)
        static void GetBooksUsingDataAdapter()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Books", conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Books");

                Console.WriteLine("\n📖 Book List (DataAdapter):");
                foreach (DataRow row in ds.Tables["Books"].Rows)
                {
                    Console.WriteLine($"{row["Id"]} - {row["Title"]} by {row["Author"]} - ₹{row["Price"]}");
                }
            }
        }
    }
}
