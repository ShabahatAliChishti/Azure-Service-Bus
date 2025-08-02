using Azure;
using Azure.Messaging.ServiceBus.Administration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace TopicsAndSubscriptions
{
    internal class Manager
    {

        private ServiceBusAdministrationClient m_AdministrationClient;

        public Manager(string connectionString)
        {
            m_AdministrationClient = new ServiceBusAdministrationClient(connectionString);
        }


        public async Task<TopicProperties> CreateTopic(string topicName)
        {
            Console.WriteLine($"Creating Topic { topicName }");

            if (await m_AdministrationClient.TopicExistsAsync(topicName))
            {
                await m_AdministrationClient.DeleteTopicAsync(topicName);
            }

            return await m_AdministrationClient.CreateTopicAsync(topicName);
        }






        public async Task<SubscriptionProperties> CreateSubscription
            (string topicName, string subscriptionName)
        {
            Console.WriteLine($"Creating Subscription { topicName }/{ subscriptionName }");

            return await m_AdministrationClient.CreateSubscriptionAsync
                (topicName, subscriptionName);
        }

        public async Task<SubscriptionProperties> CreateSubscriptionWithSqlFilter
            (string topicName, string subscriptionName, string sqlExpression)
        {
            Console.WriteLine
                ($"Creating Subscription with SQL Filter{ topicName }/{ subscriptionName } ({ sqlExpression })");

            var subscriptionOptions = new CreateSubscriptionOptions(topicName, subscriptionName);

            var ruleOptions = new CreateRuleOptions("Default", new SqlRuleFilter (sqlExpression));

            return await m_AdministrationClient.CreateSubscriptionAsync(subscriptionOptions, ruleOptions);
        }

        public async Task<SubscriptionProperties> CreateSubscriptionWithCorrelationFilter
            (string topicName, string subscriptionName, string correlationId)
        {
            Console.WriteLine
                ($"Creating Subscription with Correlation Filter{ topicName }/{ subscriptionName } ({ correlationId })");

            var subscriptionOptions = new CreateSubscriptionOptions
                (topicName, subscriptionName);

            var ruleOptions = new CreateRuleOptions
                ("Default", new CorrelationRuleFilter(correlationId));

            return await m_AdministrationClient.CreateSubscriptionAsync
                (subscriptionOptions, ruleOptions);
        }



        public async Task<List<string>> GetSubscriptionsForTopic(string topicName)
        {
            var subs = m_AdministrationClient.GetSubscriptionsAsync(topicName);

            var subsList = new List<string>();
            await foreach (var sub in subs)
            {
                subsList.Add(sub.SubscriptionName);
            }

            return subsList;
        }

    }
}
