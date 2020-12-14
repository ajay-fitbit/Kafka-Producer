using System;
using Confluent.Kafka;

namespace Kafka_Consumer
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World!");
            var config = new ConsumerConfig
            {
                GroupId = "dotnet-example-group-1",
                BootstrapServers = "SASL_SSL://pkc-ldvmy.centralus.azure.confluent.cloud:9092",
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain,
                SaslPassword = "fKxTx8FcLrzo7rZfOJWMNwt+IpT6zq35ztjfAIdFzoBXsduOFRkf6Xh0+MMlbjuu",
                SaslUsername = "4ZLET37JRARG5NXP"
            };

            using(var consumer = new ConsumerBuilder<Null, string>(config).Build())
            {
                consumer.Subscribe("kafka-test");
                while (true)
                {
                    var cr = consumer.Consume();
                    Console.WriteLine(cr.Message.Value);
                }
            }
        }
    }
}
