using System;
using System.Collections.Generic;

namespace NammaVeeduRGCET.Models
{
    public class WalletSummary
    {
        public decimal Balance { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public DateTime WalletCreatedDate { get; set; }
        public List<WalletTransaction> RecentTransactions { get; set; }

        public WalletSummary()
        {
            RecentTransactions = new List<WalletTransaction>();
        }
    }
}
