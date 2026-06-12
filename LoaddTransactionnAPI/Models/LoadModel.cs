using System.ComponentModel.DataAnnotations;

namespace LoadTransactionAPI.Models
{
    public class LoadModel
    {
        public string MobileNumber { get; set; } = "";
        public string Network { get; set; } = "";
        public string Amount { get; set; } = "";  // change decimal to string
    }
}