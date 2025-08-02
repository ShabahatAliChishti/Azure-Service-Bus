using Azure.Messaging.ServiceBus;
using ErrorHandling.Config;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ErrorHandling.DeadLetterReceiver
{
    internal class DeadLetterReceiverConsole
    {
        //private static QueueClient QueueClient;

        static async Task Main(string[] args)
        {
            Utils.WriteLine("DeadLetterReceiverConsole", ConsoleColor.White);
            Console.WriteLine();

            Thread.Sleep(3000);


            var client = new ServiceBusClient(Settings.ConnectionString);
            var processorOptions = new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 1,
                AutoCompleteMessages = false,
                SubQueue = SubQueue.DeadLetter
            };
            var processor = client.CreateProcessor(Settings.QueueName, processorOptions);

            Utils.WriteLine($"Dead letter queue path { processor.EntityPath }", ConsoleColor.Cyan);

            processor.ProcessMessageAsync += ProcessDeadLetterMessageAsync;
            processor.ProcessErrorAsync += ProcessErrorAsync;

            await processor.StartProcessingAsync();

            Utils.WriteLine("Receiving dead letter messages", ConsoleColor.Cyan);
            Console.WriteLine();

            Console.ReadLine();
            await processor.StopProcessingAsync();
            await processor.CloseAsync();


        }

        private static async Task ProcessDeadLetterMessageAsync(ProcessMessageEventArgs args)
        {
            Utils.WriteLine("Received dead letter message", ConsoleColor.Cyan);
            Utils.WriteLine($"    Content type:               { args.Message.ContentType }", 
                ConsoleColor.Green);
            Utils.WriteLine($"    DeadLetterReason:           { args.Message.DeadLetterReason }", 
                ConsoleColor.Green);
            Utils.WriteLine($"    DeadLetterErrorDescription: { args.Message.DeadLetterErrorDescription }", 
                ConsoleColor.Green);


            await args.CompleteMessageAsync(args.Message);


            Console.WriteLine();
        }


        private static async Task ProcessErrorAsync(ProcessErrorEventArgs arg)
        {
            throw new NotImplementedException();
        }



        //static void ReceiveDeadLetterMessages()
        //{
        //    var options = new MessageProceOptions(ExRcvHandler)
        //    {
        //        MaxConcurrentCalls = 1,
        //        AutoComplete = true
        //    };

        //    QueueClient.RegisterMessageHandler(ProcessDeadLetterMessage, options);

        //    Utils.WriteLine("Receiving messages", ConsoleColor.Cyan);

        //}

        //private static async Task ProcessDeadLetterMessage(Message message, CancellationToken token)
        //{
        //    Utils.WriteLine("Received dead letter message", ConsoleColor.Cyan);
        //    Utils.WriteLine($"    Content type: { message.ContentType }", ConsoleColor.Green);
        //    Utils.WriteLine($"    DeadLetterReason: { message.UserProperties["DeadLetterReason"] }", ConsoleColor.Green);
        //    Utils.WriteLine($"    DeadLetterErrorDescription: { message.UserProperties["DeadLetterErrorDescription"] }", ConsoleColor.Green);





        //    Console.WriteLine();
        //}

        //private static async Task ExRcvHandler(ExceptionReceivedEventArgs arg)
        //{
        //    Utils.WriteLine($"Exception: { arg.Exception.Message }", ConsoleColor.Yellow);
        //}


    }
}
