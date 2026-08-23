using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using Producer.Models;
using System;
using System.Text.Json;



namespace Producer
{

    class Program


    {

        static void Main()
        {

            IConfiguration builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true).
                Build();


            //var servies = new ServiceCollection();

            //servies.AddSingleton<Producer>();



            var producer = new Producer(builder);


            string connectionMyslq = builder.GetConnectionString("MySqlDatabase");

            

            string path = Path.Combine("data", "field_reports.json");

            string jsonRaw = File.ReadAllText(path);

            List<Report> reports = JsonSerializer.Deserialize<List<Report>>(jsonRaw);

            producer.ProcessReports(reports);

            
            
            

        }


    }


}