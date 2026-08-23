using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Producer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Confluent.Kafka.ConfigPropertyNames;

namespace Producer
{
    public class Producer
    {
        private IProducer<Null, string> _producer;

        private string _topicUav;

        private string _topicPerimeterSensor;

        public Producer(IConfiguration configuration)
        {
            var config
                 = new ProducerConfig
                 {
                     BootstrapServers = configuration["Kafka:BootStrap"]
                 };

            _producer = new ProducerBuilder<Null, string>(config).Build();

            _topicUav = configuration["Kafka:Topics:Uav"]!;

            _topicPerimeterSensor = configuration["Kafka:Topics:PerimeterSensor"]!;


        }


        public void ProcessReports(List<Report> reports)
        {
            foreach (Report report in reports)
            {
                if (report.AssetType == _topicUav)
                {
                    string reportStr = JsonSerializer.Serialize(report);

                    var massage = new Message<Null, string>()
                    {
                        
                        Value = reportStr
                    };

                    _producer.Produce(_topicUav, massage);


                }

                else if (report.AssetType == _topicPerimeterSensor)
                {
                    string reportStr = JsonSerializer.Serialize(report);

                    var massage = new Message<Null, string>()
                    {
                        Value = reportStr
                    };

                    _producer.Produce(_topicPerimeterSensor, massage);

                }

                else continue;
            }

            _producer.Flush(TimeSpan.FromSeconds(5));
            _producer.Dispose();

        }
    }
}