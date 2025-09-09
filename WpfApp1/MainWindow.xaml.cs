using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Microsoft.Data.SqlClient; // Cambiado de System.Data.SqlClient a Microsoft.Data.SqlClient

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        string connectionString = "Data Source=LAB1502-014\\SQLEXPRESS;" +
                                 "Initial Catalog=Tecsup2023DB;User Id=kennypc; Password=123456; TrustServerCertificate=true";

        List<Product> productos = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void CargarProductos()
        {
            productos.Clear();
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT ProductId, Name, Price FROM Students";
                    var cmd = new SqlCommand(query, conn);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Product
                            {
                                ProductId = reader.GetInt32(0),
                                Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                Price = reader.GetDecimal(2)
                            });
                        }
                    }
                }
                dgProductos.ItemsSource = null;
                dgProductos.ItemsSource = productos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string filtro = txtBuscar.Text?.Trim() ?? "";
            var filtrados = productos
                .Where(p => p.Name.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();
            dgProductos.ItemsSource = filtrados;
        }
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }
}