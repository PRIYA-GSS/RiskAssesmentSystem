using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RiskAssesmentSystem.Data; 
using RiskAssesmentSystem.Models; 
using Microsoft.EntityFrameworkCore;
namespace RiskAssesmentSystem.Services
{
    public class MainServices
    {
        private readonly AppDbContext _context;
        private readonly Filter filterService = new Filter();

        public MainServices(AppDbContext context)
        {
            _context = context;
          
        }

        //CRUD for customers
        public async Task AddCustomerAsync(string Name, int age)
        {
            var customer = new Customer { CustomerName = Name, Age = age };
            _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            List<Customer> customers = await _context.Customers.ToListAsync();
            return customers;
        }

        //CRUD For CLAIMS
        public async Task AddClaimAsync(string claimName, DateTime date, decimal amount, int Term, int customerId)
        {
            var claim = new Claim
            {
                ClaimName = claimName,
                Date = date,
                Amount = amount,
                Term=Term,
                CustomerId = customerId,
                Status = Claim.ClaimStatus.Pending
            };
            await _context.Claims.AddAsync(claim);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            List<Claim> claims = await _context.Claims.Include(c => c.Customer).ToListAsync();
            return claims;
        }

        //CRUD for RiskRules
        public async Task AddRiskRules(string property,string Operator, string Value)
        {
            var riskRule = new RiskRule
            {
                RuleProperty = property,
                RuleOperator = Operator,
                RuleValue = Value
            };
            await _context.RiskRules.AddAsync(riskRule);
            await _context.SaveChangesAsync();
        }
        public async Task<List<RiskRule>> GetAllRiskRulesAsync()
        {
            List<RiskRule> riskRules = await _context.RiskRules.ToListAsync();
            return riskRules;
        }
        //RiskScore
        public async Task<List<Claim>> CalculateRiskScoreAsync()
        {
            var claims = await _context.Claims.ToListAsync();
            var riskrules = await _context.RiskRules.ToListAsync();
            var suspicious = new List<Claim>();
            foreach (var claim in claims)
            {
                if(claim.RiskScore>0)
                {

                    suspicious.Add(claim);
                    claim.Status = Claim.ClaimStatus.Pending;
                }
                else if(claim.RiskScore>3)
                {
                    claim.Status = Claim.ClaimStatus.Rejected;
                }
                else
                {
                    claim.Status = Claim.ClaimStatus.Approved;
                }
                    foreach (var riskRule in riskrules)
                    {

                        var filtered = filterService.RiskAssesser(riskRule.RuleProperty, riskRule.RuleOperator, riskRule.RuleValue);
                        if (filtered(claim) == true)
                        {
                            claim.RiskScore += 1;
                        }

                    }
            }
            return suspicious;

        }
        //top 10 customers with highest claim amounts
        public async Task<List<(string CustomerName, decimal TotalAmt)>> Top10CustomersAsync()
        {
            var result = await _context.Claims.GroupBy(c => c.Customer.CustomerName)
                .Select(g => new { CustomerName = g.Key, TotalAmt = g.Sum(c => c.Amount) })
                .OrderByDescending(s => s.TotalAmt)
                .Take(10)
                .ToListAsync();
            return result.Select(r => (r.CustomerName, r.TotalAmt)).ToList();
        }

        //claims grouped by riskscore
        public async Task<List<(int RiskScore, List<string> ClaimNames)>> ClaimByRiskScoreAsync()
        {
            var result = await _context.Claims
                .GroupBy(c => c.RiskScore)
                .Select(g => new
                {
                    RiskScore = g.Key,
                    ClaimNames = g.Select(c => c.ClaimName).ToList()
                })
                .ToListAsync();

            return result.Select(r => (r.RiskScore, r.ClaimNames)).ToList();
        }
    }
}
