using Azure;
using Azure.Data.Tables;

namespace MessagingWebsite.Models
{
    public class ChatMessage : ITableEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Message { get; set; }

        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
