using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Laboratorio3A
{
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; } // Sin "?"
        public decimal Price { get; set; }
    }

    internal class Program
    {
        static string connectionString = "Data Source=LAB1502-014\\SQLEXPRESS;" +
                                         "Initial Catalog=Tecsup2023DB;User Id=kennypc; Pwd=123456; TrustServerCertificate=true";

        // Punto 4: Retorna lista usando DataTable (desconectado)
        static DataTable GetStudentsDataTable()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // Punto 5: Retorna lista usando objetos (conectado)
        static List<Student> GetStudentsList()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ProductId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0,
                        Name = reader["Name"] != DBNull.Value ? reader["Name"].ToString() : "",
                        Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m
                    });
                }
            }
            return students;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Listado usando DataTable:");
            DataTable dt = GetStudentsDataTable();
            foreach (DataRow row in dt.Rows)
            {
                var id = row["ProductId"] != DBNull.Value ? Convert.ToInt32(row["ProductId"]) : 0;
                var name = row["Name"] != DBNull.Value ? row["Name"].ToString() : "(Sin Nombre)";
                var price = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0m;
                Console.WriteLine($"ID: {id}, Nombre: {name}, Precio: {price}");
            }

            Console.WriteLine("\nListado usando List<Student>:");
            var students = GetStudentsList();
            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.ProductId}, Nombre: {student.Name}, Precio: {student.Price}");
            }

            Console.ReadLine();
        }
    }
}