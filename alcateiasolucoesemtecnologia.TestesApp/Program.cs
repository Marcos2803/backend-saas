// See https://aka.ms/new-console-template for more information
using Microsoft.Data.SqlClient;

var connectionString = "Data Source=192.168.0.112,1401;Initial Catalog=DbAlcateiaBarbearia;User ID=sa;Password='Lab@2025';TrustServerCertificate=True";
try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("✅ Conexão estabelecida com sucesso!");
}
catch (Exception ex)
{
    Console.WriteLine("❌ Erro ao conectar no banco:");
    Console.WriteLine(ex.Message);
}
