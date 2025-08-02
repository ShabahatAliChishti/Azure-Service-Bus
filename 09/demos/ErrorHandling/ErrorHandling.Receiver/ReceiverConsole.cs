using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using ErrorHandling.Config;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace ErrorHandling.Receiver
{
    internal class ReceiverConsole
    {
        private static ServiceBusSender ForwardingSender;

        static async Task Main(string[] args)
        {
            Utils.WriteLine("ReceiverConsole", ConsoleColor.White);
            Console.WriteLine();

            await CreateQueue();

            var client = new ServiceBusClient(Settings.ConnectionString);
            ForwardingSender = client.CreateSender(Settings.ForwardingQueueName);

            ReceiveMessages();

            
        }



        static async void ReceiveMessages()
        {
            var client = new ServiceBusClient(Settings.ConnectionString);

            var options = new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 1,
                AutoCompleteMessages = false
            };

            var processor = client.CreateProcessor(Settings.QueueName, options);
            processor.ProcessMessageAsync += ProcessMessage;
            processor.ProcessErrorAsync += ProcessError;

            await processor.StartProcessingAsync();
            Utils.WriteLine("Receiving messages", ConsoleColor.Cyan);
            Console.ReadLine();

            await processor.StopProcessingAsync();
            await processor.CloseAsync();

        }

        private static async Task ProcessError(ProcessErrorEventArgs arg)
        {
            Utils.WriteLine($"Exception: { arg.Exception.Message }", ConsoleColor.Yellow);
        }



        private static async Task ProcessMessage(ProcessMessageEventArgs args)
        {
            Utils.WriteLine("Received: " + args.Message.ContentType, ConsoleColor.Cyan);

            switch (args.Message.ContentType)
            {
                case "text/plain":
                    await ProcessTextMessage(args);
                    break;
                case "application/json":
                    await ProcessJsonMessage(args);
                    break;
                default:
                    Console.WriteLine("Received unknown message: " + args.Message.ContentType);



                    // Comment in to dead letter message
                    //await args.DeadLetterMessageAsync(args.Message, "Unknown message type",
                    //    "The message type: " + args.Message.ContentType + " is not known.");

                    break;
            }

        }

        private static async Task ProcessTextMessage(ProcessMessageEventArgs args)
        {
            var body = args.Message.Body.ToString();

            Utils.WriteLine($"Text message: { body } - DeliveryCount: { args.Message.DeliveryCount }", ConsoleColor.Green);


            try
            {
                // Send a message to the forwarding queue
                var forwardingMessage = new ServiceBusMessage();
                await ForwardingSender.SendMessageAsync(forwardingMessage);
                

                // Complete the message if successfully processed
                await args.CompleteMessageAsync(args.Message);

                Utils.WriteLine("Processed message", ConsoleColor.Cyan);
            }
            catch (Exception ex)
            {
                Utils.WriteLine($"Exception: {  ex.Message }", ConsoleColor.Yellow);

                // Comment in to abandon message
                //await args.AbandonMessageAsync(args.Message);

                // Comment in to dead-letter the message after 5 processing attempts
                //if (args.Message.DeliveryCount > 5)
                //{
                //    await args.DeadLetterMessageAsync(args.Message, ex.Message, ex.ToString());
                //}
                //else
                //{
                //    // Abandon the message
                //    //await args.AbandonMessageAsync(args.Message);
                //}
            }
        }


        private static async Task ProcessJsonMessage(ProcessMessageEventArgs args)
        {
            var body = args.Message.Body.ToString();
            Utils.WriteLine($"JSON message { body }" + body, ConsoleColor.Green);

            try
            {
                dynamic data = JsonConvert.DeserializeObject(body);
                Utils.WriteLine($"      Name: { data.contact.name }", ConsoleColor.Green);
                Utils.WriteLine($"      Twitter: { data.contact.twitter }", ConsoleColor.Green);

                // Complete the message if successfully processed
                await args.CompleteMessageAsync(args.Message);
                Utils.WriteLine("Processed message", ConsoleColor.Cyan);
            }
            catch (Exception ex)
            {
                Utils.WriteLine($"Exception: {  ex.Message }", ConsoleColor.Yellow);

                //Dead-letter the message
                //await args.DeadLetterMessageAsync(args.Message, ex.Message, ex.ToString());
            }
        }


        private static async Task CreateQueue()
        {
            var administrationClient = new ServiceBusAdministrationClient(Settings.ConnectionString);

            if (!await administrationClient.QueueExistsAsync(Settings.QueueName))
            {
                await administrationClient.CreateQueueAsync
                    (new CreateQueueOptions(Settings.QueueName)
                {
                    LockDuration = TimeSpan.FromSeconds(5)
                });
            }
            if (!await administrationClient.QueueExistsAsync(Settings.ForwardingQueueName))
            {
                await administrationClient.CreateQueueAsync(Settings.ForwardingQueueName);
            }
        }


    }
}
