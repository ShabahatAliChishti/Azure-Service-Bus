using Azure.Messaging.ServiceBus;
using RequestResponseMessaging.Config;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace RequestResponseMessaging.Client
{
    internal class ClientConsole
    {
        


        static async Task Main(string[] args)
        {
            Console.WriteLine("Client Console");

            // Create service bus client and message sender.
            var serviceBusClient = new ServiceBusClient(AccountDetails.ConnectionString);
            var messageSender = serviceBusClient.CreateSender
                (AccountDetails.RequestQueueName);

            while (true)
            {
                Console.WriteLine("Enter text:");
                string text = Console.ReadLine();

                // Create a session identifyer for the response message
                string responseSessionId = Guid.NewGuid().ToString();

                // Create a message using text as the body.
                var requestMessage = new ServiceBusMessage(text);

                // Set the appropriate message properties.
                requestMessage.ReplyToSessionId = responseSessionId;

                var stopwatch = Stopwatch.StartNew();

                // Send the message on the request queue.
                await messageSender.SendMessageAsync(requestMessage);

                // Accept a message session.
                var responseSession = await serviceBusClient.AcceptSessionAsync
                    (AccountDetails.ResponseQueueName, responseSessionId);


                // Receive the response message.
                var responseMessage = await responseSession.ReceiveMessageAsync();
                if (responseMessage != null)
                {


                    stopwatch.Stop();

                    // Close the session, we got the message.
                    await responseSession.CloseAsync();


                    // Deserialise the message body to echoText.
                    string echoText = responseMessage.Body.ToString();

                    Console.WriteLine(echoText);
                    Console.WriteLine($"Time: { stopwatch.ElapsedMilliseconds } ms.");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Request-response opperation timed out.");
                }


            }
            
        }
    }
}
