namespace PV.Application.Options
{
    public class TransactionProcessingOptions
    {
        public int MaxRetries { get; set; }
        public int BaseBackoffMs { get; set; }
    }
}
