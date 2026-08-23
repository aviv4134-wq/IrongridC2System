using Confluent.Kafka;
using Consumer.Servies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;


namespace Consumer
{


    class Program


    {

        static async Task Main()
        {
            IConfiguration builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true).
                Build();

            string topicPerimeterSensor = builder["Kafka:Topics:PerimeterSensor"]!;
            string topicUAV = builder["Kafka:Topics:Uav"]!;
            string[] topics = [topicUAV, topicPerimeterSensor];
           
            string connectioSql = builder.GetConnectionString("MySqlDatabase")!;

            var servies = new ServiceCollection();

            servies.AddDbContext<IronGridApplication>(options =>
            options.UseMySql(connectioSql, ServerVersion.AutoDetect(connectioSql)));

            //servies.AddScoped<IronGridApplication>();


            servies.AddScoped<IronSqlServies>();

            var provider = servies.BuildServiceProvider();


            var config   =  new ConsumerConfig
            {
                BootstrapServers = builder["Kafka:BootStrap"],
                EnableAutoCommit = false,
                GroupId = builder["kafka:GroupId"],
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

          var consumer = new ConsumerBuilder<Null, string>(config).Build();


          consumer.Subscribe(topics);

            while (true)
            {
                var resoult = consumer.Consume(TimeSpan.FromSeconds(4));
                if (resoult == null || resoult.Message?.Value == null)
                    continue;
                if (resoult.Topic == topicUAV)
                {

                    using (var scope = provider.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<IronSqlServies>();
                        await db.ProcessUav(resoult.Message.Value);

                    }
                    consumer.Commit();
                }

                else
                {
                    using (var scope = provider.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<IronSqlServies>();
                        await db.ProcessSensors(resoult.Message.Value);

                    }
                    consumer.Commit();

                }
                
            }

        }
    }
}