
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Newtonsoft.Json;
using RfidCheckout.Config;
using RfidCheckout.DataContracts;
using System;
using System.Threading.Tasks;

namespace RfidCheckout.Checkout
{
    internal class CheckoutConsole
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Checkout Console");

            // Create the ServiceBusAdministrationClient.
            var serviceBusAdministrationClient = new 
                ServiceBusAdministrationClient(AccountDetails.ConnectionString);

            // Delete the queue if it exists.
            if (await serviceBusAdministrationClient.QueueExistsAsync(AccountDetails.QueueName))
            {
                await serviceBusAdministrationClient.DeleteQueueAsync(AccountDetails.QueueName);
            }

            // Specify the queue options.
            var rfidCreateQueueOptions =
                new CreateQueueOptions(AccountDetails.QueueName)
                {
                    // Comment in to require duplicate detection
                    //RequiresDuplicateDetection = true,
                    //DuplicateDetectionHistoryTimeWindow = TimeSpan.FromMinutes(10),

                    // Comment in to require sessions
                    RequiresSession = true
                };


            // Create a queue based on the queue options.
            await serviceBusAdministrationClient.CreateQueueAsync(rfidCreateQueueOptions);

            // Create a message receiver.
            var serviceBusClient = new ServiceBusClient(AccountDetails.ConnectionString);

            // Comment out to use a message session
            var messageReceiver = serviceBusClient.CreateReceiver(AccountDetails.QueueName);

            Console.WriteLine("Receiving tag read messages...");
            while (true)
            {
                int receivedCount = 0;
                double billTotal = 0.0;

                
                Console.ForegroundColor = ConsoleColor.Cyan;


                // Comment in to use a message session
                //var sessionReceiver = await
                //      serviceBusClient.AcceptNextSessionAsync(AccountDetails.QueueName);
                //Console.WriteLine("Accepted session: " + sessionReceiver.SessionId);



                Console.ForegroundColor = ConsoleColor.Yellow;


                while (true)
                {
                    // Receive a tag read message.

                    // Swap comments to use a message session
                    var receivedTagRead = await messageReceiver.ReceiveMessageAsync(TimeSpan.FromSeconds(5));
                    //var receivedTagRead = await sessionReceiver.ReceiveMessageAsync(TimeSpan.FromSeconds(1));

                    if (receivedTagRead != null)
                    {
                        // Process the message.
                        var rfidJson = receivedTagRead.Body.ToString();
                        var rfidTag = JsonConvert.DeserializeObject<RfidTag>(rfidJson);
                        Console.WriteLine("Bill for {0}", rfidTag.Product);
                        receivedCount++;
                        billTotal += rfidTag.Price;

                        // Swap comments to use a message session
                        await messageReceiver.CompleteMessageAsync(receivedTagRead);
                        //await sessionReceiver.CompleteMessageAsync(receivedTagRead);
                    }
                    else
                    {
                        // Comment in to use a message session
                        //await sessionReceiver.CloseAsync();
                        break;
                    }
                }

                if (receivedCount > 0)
                {
                    // Bill the customer.
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine
                        ("Bill customer ${0} for {1} items.", billTotal, receivedCount);
                    Console.WriteLine();
                    Console.ResetColor();
                }

            }


        }
    }
}
