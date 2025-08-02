using Azure.Messaging.ServiceBus;
using ErrorHandling.Config;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ErrorHandling.Sender
{
    internal class SenderConsole
    {
        private static ServiceBusSender Sender;



        static async Task Main(string[] args)
        {
            Console.WriteLine("Sender Console");
            Console.WriteLine();

            Thread.Sleep(3000);

            var client = new ServiceBusClient(Settings.ConnectionString);
            Sender = client.CreateSender(Settings.QueueName);


            while (true)
            {
                Console.WriteLine("text/json/poison/unknown/exit?");

                var messageType = Console.ReadLine().ToLower();

                if (messageType == "exit")
                {
                    break;
                }

                switch (messageType)
                {
                    case "text":
                        await SendMessage("Hello", "text/plain");
                        break;
                    case "json":
                        await SendMessage("{\"contact\": {\"name\": \"Alan\",\"twitter\": \"@alansmith\" }}", "application/json");
                        break;
                    case "poison":
                        await SendMessage("<contact><name>Alan</name><twitter>@alansmith</twitter></contact>", "application/json");
                        break;
                    case "unknown":
                        await SendMessage("Unknown message", "application/unknown");
                        break;

                    default:
                        Console.WriteLine("What?");
                        break;
                }
            }

            await Sender.CloseAsync();
        }



        static async Task SendMessage(string text, string contentType)
        {

            try
            {
                var message = new ServiceBusMessage(text);
                message.ContentType = contentType;
                Utils.WriteLine($"Created Message: { text }", ConsoleColor.Cyan);

                await Sender.SendMessageAsync(message);
                Utils.WriteLine("Sent Message", ConsoleColor.Cyan);
            }
            catch (Exception ex)
            {
                Utils.WriteLine(ex.Message, ConsoleColor.Yellow);
            }
        }



    }
}
