using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace TopicsAndSubscriptions
{
    internal class TopicSender
    {
        private ServiceBusSender m_Sender;

        public TopicSender(string connectionString, string topicName)
        {
            var client = new ServiceBusClient(connectionString);
            m_Sender = client.CreateSender(topicName);
        }

        public async Task SendOrderMessage(Order order)
        {
            Console.WriteLine($"{ order.ToString() }");

            // Serialize the order to JSON
            var orderJson = JsonConvert.SerializeObject(order);

            // Create a message containing the serialized order Json
            var message = new ServiceBusMessage(orderJson);

            // Promote properties...       
            message.ApplicationProperties.Add("region", order.Region);
            message.ApplicationProperties.Add("items", order.Items);
            message.ApplicationProperties.Add("value", order.Value);
            message.ApplicationProperties.Add("loyalty", order.HasLoyltyCard);

            

            // Set the correlation Id
            message.CorrelationId = order.Region;

            // Send the message
            await m_Sender.SendMessageAsync(message);
        }

        public async Task Close()
        {
            await m_Sender.CloseAsync();
        }
    }
}
