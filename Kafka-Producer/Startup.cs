using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Kafka_Producer
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //Kafka - Producer Config
            var config = new ProducerConfig
            {
                BootstrapServers = "SASL_SSL://pkc-ldvmy.centralus.azure.confluent.cloud:9092",
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain,
                SaslPassword = "fKxTx8FcLrzo7rZfOJWMNwt+IpT6zq35ztjfAIdFzoBXsduOFRkf6Xh0+MMlbjuu",
                SaslUsername = "4ZLET37JRARG5NXP"
                //MessageSendMaxRetries = 3
                //SslCaLocation = "../cacert.pem"
                //Debug = "all"
            };

            //Consumer Config
            var con_config = new ConsumerConfig
            {
                GroupId = "dotnet-example-group-1",
                BootstrapServers = "SASL_SSL://pkc-ldvmy.centralus.azure.confluent.cloud:9092",
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain,
                SaslPassword = "fKxTx8FcLrzo7rZfOJWMNwt+IpT6zq35ztjfAIdFzoBXsduOFRkf6Xh0+MMlbjuu",
                SaslUsername = "4ZLET37JRARG5NXP",
                EnableAutoCommit = false,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            //var producerConfig = new ProducerConfig();
            Configuration.Bind("producer", config);
            Configuration.Bind("consumer", con_config);

            services.AddSingleton<ProducerConfig>(config);
            services.AddSingleton<ConsumerConfig>(con_config);

            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                //endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=api/Producer}/{action=GetUsers}/{id?}");
            });
        }
    }
}
