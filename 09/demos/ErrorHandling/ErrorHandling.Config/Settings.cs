namespace ErrorHandling.Config
{
    public static class Settings
    {
        //ToDo: Enter a valid Service Bus connection string
        public static string ConnectionString = "";
        public static string QueueName = "errorhandling";
        public static string ForwardingQueueName = "errorhandlingforwarding";
    }
}
