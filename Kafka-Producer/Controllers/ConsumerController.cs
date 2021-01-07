using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;
using Kafka_Producer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kafka_Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsumerController : ControllerBase
    {
        private ConsumerConfig _config;

        public ConsumerController(ConsumerConfig con_config)
        {
            this._config = con_config;
        }

        [HttpGet("receive")]
        public ActionResult Get()
        {
            using (var consumer = new ConsumerBuilder<Null, string>(_config).Build())
            {
                consumer.Subscribe("kafka-test");
                while (true)
                {
                    var cr = consumer.Consume();
                    string msg = cr.Message.Value;
                    return Ok(msg);
                }
            }
        }
    }
}
