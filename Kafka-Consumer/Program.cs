using System;
using System.Collections.Generic;
using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Newtonsoft.Json;

namespace Kafka_Consumer
{
    class Program
    {
        static void Main(string[] args)
        {
            var config = new ConsumerConfig
            {
                GroupId = "dotnet-example-group-1",
                BootstrapServers = "SASL_SSL://pkc-ldvmy.centralus.azure.confluent.cloud:9092",
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain,
                SaslPassword = "fKxTx8FcLrzo7rZfOJWMNwt+IpT6zq35ztjfAIdFzoBXsduOFRkf6Xh0+MMlbjuu",
                SaslUsername = "4ZLET37JRARG5NXP",
                EnableAutoCommit = false,
                AutoOffsetReset = AutoOffsetReset.Earliest,
            };

            using (var consumer = new ConsumerBuilder<Null, string>(config)
                .SetErrorHandler((_, e) => Console.WriteLine($"Error: { e.Reason}"))
                .Build())
            {
                consumer.Subscribe("NewUserCreationRequest");
                try
                {
                    while (true)
                    {
                        try
                        {
                            var cr = consumer.Consume();
                            Console.WriteLine(cr.Message.Value);
                        }
                        catch (ConsumeException e)
                        {
                            Console.WriteLine($"Consume Error: {e.Error.Reason}");
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    consumer.Close();
                }
            }
        }
    }
}
