using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace RiskAssesmentSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required]
        public string? CustomerName{ get; set; }
        public int Age{ get; set; }
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();

    }
}
