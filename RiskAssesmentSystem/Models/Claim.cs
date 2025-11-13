using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiskAssesmentSystem.Models
{
    public class Claim
    {
        public int ClaimId{ get; set; }
        public string ClaimName{ get; set; }
        public enum ClaimStatus { Pending,Approved,Rejected }
        public ClaimStatus Status { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public int Term{ get; set; }
        public int RiskScore { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public ICollection<RiskRule> RiskRules { get; set; } = new List<RiskRule>();
    }
}
