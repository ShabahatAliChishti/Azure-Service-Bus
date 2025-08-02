using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace TopicsAndSubscriptions
{
    internal class SubscriptionReceiver
    {
        private ServiceBusReceiver m_Receiver;

        public SubscriptionReceiver
            (string connectionString, string topicName, string subscriptionName)
        {
            var client = new ServiceBusClient(connectionString);
            m_Receiver = client.CreateReceiver(topicName, subscriptionName);
        }


        public async Task ReceiveAndProcessOrders()
        {
            while (true)
            {
                var message = await m_Receiver.ReceiveMessageAsync
                    (TimeSpan.FromSeconds(1));

                if (message != null)
                {
                    // Deserialize the message body.
                    var orderJson = message.Body.ToString();
                    var order = JsonConvert.DeserializeObject<Order>(orderJson);

                    Console.WriteLine($"{ order.ToString() }");

                    // Complete the message
                    await m_Receiver.CompleteMessageAsync(message);
                }
                else
                {
                    break;
                }
            }
        }



        public async Task Close()
        {
            await m_Receiver.CloseAsync();
        }
    }
}
