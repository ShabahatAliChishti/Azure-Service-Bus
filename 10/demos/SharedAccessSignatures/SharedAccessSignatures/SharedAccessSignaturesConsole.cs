using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedAccessSignatures
{
    internal class SharedAccessSignaturesConsole
    {
        static string TopicName = "ordertopicsecurity";

        static async Task Main(string[] args)
        {

            Console.ForegroundColor = ConsoleColor.Cyan;


            await CreateTopicAndSubscriptions();
            Console.WriteLine("Done!");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press enter to send messages");
            Console.ReadLine();


            var headOfficeConnectionString = ConfigurationManager.AppSettings["headOffice"];

            try
            {
                // Create a message sender using the head office credentials
                var client = new ServiceBusClient(headOfficeConnectionString);
                var sender = client.CreateSender(TopicName);


                Console.WriteLine("Sending orders...");

                // Send five orders with different properties.
                await SendOrder(sender, new Order()
                {
                    Name = "Loyal Customer",
                    Value = 19.99,
                    Region = "USA",
                    Items = 1,
                    HasLoyltyCard = true
                });

                await SendOrder(sender, new Order()
                {
                    Name = "Large Order",
                    Value = 49.99,
                    Region = "USA",
                    Items = 50,
                    HasLoyltyCard = false
                });

                await SendOrder(sender, new Order()
                {
                    Name = "High Value Order",
                    Value = 749.45,
                    Region = "USA",
                    Items = 45,
                    HasLoyltyCard = false
                });

                await SendOrder(sender, new Order()
                {
                    Name = "Loyal Europe Order",
                    Value = 49.45,
                    Region = "EU",
                    Items = 3,
                    HasLoyltyCard = true
                });

                await SendOrder(sender, new Order()
                {
                    Name = "UK Order",
                    Value = 49.45,
                    Region = "UK",
                    Items = 3,
                    HasLoyltyCard = false
                });


                // Close the TopicClient.
                await sender.CloseAsync();
            }
            catch (UnauthorizedAccessException ex)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }


            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press enter to receive messages");
            Console.ReadLine();

            // Receive all messages from the ordertopic subscriptions.
            await ReceiveFromSubscriptions(TopicName);

            Console.ReadLine();

        }


        static async Task CreateTopicAndSubscriptions()
        {
            Console.WriteLine("Recreate topic and subscriptions?");
            var response = Console.ReadLine();
            if (!response.ToLower().StartsWith("y"))
            {
                return;
            }

            var headOfficeConnectionString = ConfigurationManager.AppSettings["headoffice"];

            var administrationClient = new ServiceBusAdministrationClient(headOfficeConnectionString);

            try
            {
                // Delete and recreate the topic
                if (await administrationClient.TopicExistsAsync(TopicName))
                {
                    await administrationClient.DeleteTopicAsync(TopicName);
                }
                await administrationClient.CreateTopicAsync(TopicName);

                // Subscriptions for the regions
                await administrationClient.CreateSubscriptionAsync(new CreateSubscriptionOptions(
                    TopicName, "usaSubscription"),
                    new CreateRuleOptions("Default", new SqlRuleFilter("Region = 'USA'")));

                await administrationClient.CreateSubscriptionAsync(new CreateSubscriptionOptions(
                    TopicName, "euSubscription"),
                    new CreateRuleOptions("Default", new SqlRuleFilter("Region = 'EU'")));

                await administrationClient.CreateSubscriptionAsync(new CreateSubscriptionOptions(
                    TopicName, "ukSubscription"),
                    new CreateRuleOptions("Default", new SqlRuleFilter("Region = 'UK'")));
            }
            catch (UnauthorizedAccessException ex)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
        }




        static async Task SendOrder(ServiceBusSender sender, Order order)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Sending {0}...", order.Name);

            var orderJson = JsonConvert.SerializeObject(order);

            // Create a message from the order.
            var orderMsg = new ServiceBusMessage(orderJson);

            // Promote properties.
            orderMsg.ApplicationProperties.Add("Region", order.Region);

            try
            {
                // Send the message.
                await sender.SendMessageAsync(orderMsg);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Done!");
        }

        private static async Task ReceiveFromSubscriptions(string topicPath)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Receiving from topic {0} subscriptions.", topicPath);


            try
            {

                var headOfficeConnectionString = ConfigurationManager.AppSettings["headOffice"];

                var managementClient = new ServiceBusAdministrationClient(headOfficeConnectionString);

                var subs = managementClient.GetSubscriptionsAsync(topicPath);

                var subscriptions = new string[] { "euSubscription", "ukSubscription", "usaSubscription" };

                // Loop through the subscriptions in a topic.
                foreach (var subscription in subscriptions)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("  Receiving from subscription {0}...", subscription);


                    var subOfficeConnectionString = ConfigurationManager.AppSettings[subscription];

                    // Create a message receiver using the sub-office connection string
                    var client = new ServiceBusClient(subOfficeConnectionString);
                    var receiver = client.CreateReceiver(TopicName, subscription);

                    try
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        while (true)
                        {
                            var message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(2));

                            if (message != null)
                            {
                                Console.WriteLine($"{ message.Body.ToString() }");
                                await receiver.CompleteMessageAsync(message);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    catch (UnauthorizedAccessException ex)
                    {

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }




                }
            }
            catch (UnauthorizedAccessException ex)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
            Console.ResetColor();
        }

    }
}
