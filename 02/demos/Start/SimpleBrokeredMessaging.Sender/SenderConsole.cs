using System;
using System.Threading.Tasks;

namespace SimpleBrokeredMessaging.Sender
{
    internal class SenderConsole
    {

        //ToDo: Enter a valid Service Bus connection string
        static string ConnectionString = "";
        static string QueueName = "demoqueue";

        static string Sentance = "Microsoft Azure Service Bus.";


        static async Task Main(string[] args)
        {
            // Create a service bus client


            // Create a service bus sender

            

            // Send some messages
            Console.WriteLine("Sending messages...");
            foreach (var character in Sentance)
            {


                Console.WriteLine($"    Sent: { character }");
            }

            // Close the sender


            Console.WriteLine("Sent messages.");
            Console.ReadLine();
        }
    }
}
