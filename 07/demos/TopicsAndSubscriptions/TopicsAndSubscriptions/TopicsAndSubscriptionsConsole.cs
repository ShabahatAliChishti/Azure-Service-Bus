using Azure.Messaging.ServiceBus;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TopicsAndSubscriptions
{
    internal class TopicsAndSubscriptionsConsole
    {

        private static string ServiceBusConnectionString = "";
        private static string OrdersTopicName = "Orders";


        static async Task Main(string[] args)
        {
            Console.WriteLine("Topics and Subscriptions Console");

            PrompAndWait("Press enter to create topic and subscriptions...");
            await CreateTopicsAndSubscriptions();

            PrompAndWait("Press enter to send order messages...");
            await SendOrderMessages();

            PrompAndWait("Press enter to receive order messages...");
            await ReceiveOrdersFromAllSubscriptions();

            PrompAndWait("Topics and Subscriptions Console Complete");
        }



        static async Task CreateTopicsAndSubscriptions()
        {
            var manager = new Manager(ServiceBusConnectionString);

            await manager.CreateTopic(OrdersTopicName);
            await manager.CreateSubscription(OrdersTopicName, "AllOrders");

            await manager.CreateSubscriptionWithSqlFilter
                (OrdersTopicName, "UsaOrders", "region = 'USA'");
            await manager.CreateSubscriptionWithSqlFilter
                (OrdersTopicName, "EuOrders", "region = 'EU'");

            await manager.CreateSubscriptionWithSqlFilter
                (OrdersTopicName, "LargeOrders", "items > 30");
            await manager.CreateSubscriptionWithSqlFilter
                (OrdersTopicName, "HighValueOrders", "value > 500");

            await manager.CreateSubscriptionWithSqlFilter
                (OrdersTopicName, "LoyaltyCardOrders", "loyalty = true AND region = 'USA'");

            await manager.CreateSubscriptionWithCorrelationFilter
                (OrdersTopicName, "UkOrders", "UK");

        }

        static async Task SendOrderMessages()
        {
            var orders = CreateTestOrders();

            var sender = new TopicSender(ServiceBusConnectionString, OrdersTopicName);

            foreach (var order in orders)
            {
                await sender.SendOrderMessage(order);
            }

            // Always be a good Service Bus citizan...
            await sender.Close();
        }

        static async Task ReceiveOrdersFromAllSubscriptions()
        {
            var manager = new Manager(ServiceBusConnectionString);

            // Get the subscriptions from our topic...
            var subscriptions = await manager.GetSubscriptionsForTopic(OrdersTopicName);

            // Loop through the subscriptions and process subscriptions order messages.
            foreach (var subscription in subscriptions)
            {
                WriteLine($"Receiving orders from { subscription }...");

                var receiver = new SubscriptionReceiver
                    (ServiceBusConnectionString, OrdersTopicName, subscription);
                await receiver.ReceiveAndProcessOrders();
                await receiver.Close();
            }
        }




        static List<Order> CreateTestOrders()
        {
            var orders = new List<Order>();

            orders.Add(new Order()
            {
                Name = "Loyal Customer",
                Value = 19.99,
                Region = "USA",
                Items = 1,
                HasLoyltyCard = true
            });
            orders.Add(new Order()
            {
                Name = "Large Order",
                Value = 49.99,
                Region = "USA",
                Items = 50,
                HasLoyltyCard = false
            });
            orders.Add(new Order()
            {
                Name = "High Value",
                Value = 749.45,
                Region = "USA",
                Items = 45,
                HasLoyltyCard = false
            });
            orders.Add(new Order()
            {
                Name = "Loyal Europe",
                Value = 49.45,
                Region = "EU",
                Items = 3,
                HasLoyltyCard = true
            });
            orders.Add(new Order()
            {
                Name = "UK Order",
                Value = 49.45,
                Region = "UK",
                Items = 3,
                HasLoyltyCard = false
            });

            // Feel free to add more orders if you like.


            return orders;
        }

        static void WriteLine(string text)
        {
            var temp = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ForegroundColor = temp;
        }

        static void PrompAndWait(string text)
        {
            var temp = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ForegroundColor = temp;
            Console.ReadLine();
        }


    }
}
