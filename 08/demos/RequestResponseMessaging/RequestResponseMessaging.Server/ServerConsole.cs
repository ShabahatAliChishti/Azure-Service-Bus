using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using RequestResponseMessaging.Config;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RequestResponseMessaging.Server
{
    internal class ServerConsole
    {


        static ServiceBusSender ServiceBusSender;

        static async Task Main(string[] args)
        {
            Console.WriteLine("Server Console");


            // Create a new administration client
            var serviceBusAdministrationClient = new ServiceBusAdministrationClient
                (AccountDetails.ConnectionString);

            Console.Write("Creatng queues...");

            // Delete any existing queues
            if (await serviceBusAdministrationClient.QueueExistsAsync
                (AccountDetails.RequestQueueName))
            {
                await serviceBusAdministrationClient.DeleteQueueAsync
                    (AccountDetails.RequestQueueName);
            }

            if (await serviceBusAdministrationClient.QueueExistsAsync
                (AccountDetails.ResponseQueueName))
            {
                await serviceBusAdministrationClient.DeleteQueueAsync
                    (AccountDetails.ResponseQueueName);
            }

            // Create Request Queue
            await serviceBusAdministrationClient.CreateQueueAsync
                (AccountDetails.RequestQueueName);

            // Create Response With Sessions 
            var responseQueueOptions =
                new CreateQueueOptions(AccountDetails.ResponseQueueName)
                {
                    RequiresSession = true
                };
            await serviceBusAdministrationClient.CreateQueueAsync(responseQueueOptions);

            Console.WriteLine("Done!");

            // Create a service bus client
            var serviceBusClient = new ServiceBusClient(AccountDetails.ConnectionString);

            // Create a sender on the response queue.
            ServiceBusSender = serviceBusClient.CreateSender
                (AccountDetails.ResponseQueueName);

            // Create and start a message processor
            var processorOptions = new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 10,
                AutoCompleteMessages = false,
                MaxAutoLockRenewalDuration = TimeSpan.FromMinutes(1)
            };

            var processor = serviceBusClient.CreateProcessor
                (AccountDetails.RequestQueueName, processorOptions);
            processor.ProcessMessageAsync += ProcessRequestResponseMessageAsync;
            processor.ProcessErrorAsync += ProcessErrorAsync;

            await processor.StartProcessingAsync();

            Console.WriteLine("Processing request response messages.");
            Console.ReadLine();

            // Stop and close the processor
            await processor.StopProcessingAsync();
            await processor.CloseAsync();

            // Close the sender
            await ServiceBusSender.CloseAsync();

        }


        private static async Task ProcessRequestResponseMessageAsync
            (ProcessMessageEventArgs args)
        {
            string text = args.Message.Body.ToString();
            Console.WriteLine("Received: " + text);

            Thread.Sleep(5000);

            string echoText = "Echo: " + text;

            // Create a response message using echoText as the message body.
            var responseMessage = new ServiceBusMessage(echoText);

            // Set the session id
            responseMessage.SessionId = args.Message.ReplyToSessionId;

            // Send the response message.
            await ServiceBusSender.SendMessageAsync(responseMessage);

            // Complete the request message
            await args.CompleteMessageAsync(args.Message);

            Console.WriteLine("Sent: " + echoText);

        }

        private static async Task ProcessErrorAsync(ProcessErrorEventArgs arg)
        {
            throw new NotImplementedException();
        }


    }
}
