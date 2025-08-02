using System;

namespace RfidCheckout.Config
{
    public class AccountDetails
    {
        //ToDo: Enter a valid Serivce Bus connection string
        public static string ConnectionString = "Endpoint=sb://simplemessaging.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=wEiv2yrJiy/jShH6cP4OdQ7YelpWTPwfsgpLKL0Uw/E=";
        public static string QueueName = "rfidcheckout";
    }
}
