using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Kafka_Producer.Models;

namespace Kafka_Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProducerController : ControllerBase
    {
        private ProducerConfig _config;
        public ProducerController(ProducerConfig config)
        {
            this._config  = config ;
        }


        [HttpPost("send")]
        public async Task<ActionResult> Get(string topic, [FromBody]Users user)
        {
            string Msg = "";
            string serializedEmployee = JsonConvert.SerializeObject(user);
            try
            {
                using (var producer = new ProducerBuilder<Null, string>(_config).Build())
                {
                    await producer.ProduceAsync(topic, new Message<Null, string> { Value = serializedEmployee })
                        .ContinueWith(t => t.IsFaulted
                            ? Msg = $"error producing message: {t.Exception.Message}"
                            : Msg = $"produced to: {t.Result.TopicPartitionOffset}");
                    producer.Flush(TimeSpan.FromSeconds(10));
                    return Ok(Msg);
                }
            }catch (ProduceException<string, string> e)
            {
                return Ok($"Failed to Deliver msg: {e.Message} [{e.Error.Code}]");
            }
        }
    }
}
