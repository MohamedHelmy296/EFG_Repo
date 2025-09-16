using System.Security.Cryptography.X509Certificates;

namespace MyApi.Models
{
    public class newProcessedRequests
    {
        public int ID {  get; set; }
        public int JobId { get; set; }
        public string? JobName { get; set; }
        public string TraceID { get; set; } = "";
        public int? ClientId { get; set; }
        public string? CompanyCode { get; set; }
        public int? MCSDAllocationTypesID { get; set; }
        public int? MarketID { get; set; }
        public int? SecurityID { get; set; }
        public int? CustodyServiceId { get; set; }
        public int? ClientAccCustodyID { get; set; }
        public decimal? Quantity { get; set; }
        public DateTime? ProcessedAt { get; set; }

    }
}
