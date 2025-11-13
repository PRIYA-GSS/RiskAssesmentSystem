using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiskAssesmentSystem.Models
{
    public class RiskRule
    {
        public int Id { get; set; }
        public string RuleProperty { get; set; }
        public string RuleOperator { get; set; }
        public string  RuleValue { get; set; }

        public ICollection<Claim> Claims { get; set; } = new List<Claim>();

    }
}
