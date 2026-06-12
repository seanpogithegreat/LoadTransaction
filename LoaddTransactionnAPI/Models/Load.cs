namespace LoadTransactionAPI.Models
{
    public class Load
    {
        public int Id { get; set; }
        public string MobileNumber { get; set; } = "";
        public string Network { get; set; } = "";
        public string Amount { get; set; } = ""; 
    }
}