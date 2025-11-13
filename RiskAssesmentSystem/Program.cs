// See https://aka.ms/new-console-template for more information
using RiskAssesmentSystem.Data;
using RiskAssesmentSystem.Services;
using System;
using System.Threading.Tasks;   
using RiskAssesmentSystem.Models;
class Program
{
    static async Task Main(string[] args)
    {
        var context = new AppDbContext();
        var Service = new MainServices(context);
        while (true)
        {
            Console.WriteLine("\n=== Fraud Detection System ===");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Add Claim");
            Console.WriteLine("3. View All Customers");
            Console.WriteLine("4. View All Claims");
            Console.WriteLine("5. Add Risk Rule");
            Console.WriteLine("6. View Risk Rules");
            Console.WriteLine("7. View Suspicious Claims");
        
            Console.WriteLine("8. View Top 10 Claim with highest amounts");
            Console.WriteLine("10. View Claims by Risk Levels");
            Console.WriteLine("11. Exit");
            Console.Write("Choose an option: ");
            var choice = Console.ReadLine();
            switch(choice)
            {
                case "1":
                    Console.WriteLine("Enter Name");
                    string Name = Console.ReadLine();
                    Console.WriteLine("Enter Age");
                    int Age = int.Parse(Console.ReadLine());
                    Service.AddCustomerAsync(Name, Age);
                    break;

                case "2":
                    Console.WriteLine("Enter claim Name");
                    string claimName = Console.ReadLine();
                    Console.WriteLine("Enter Date(yyyy-mm-dd)");
                    DateTime date = DateTime.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Amount");
                    decimal amount = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Term");
                    int Term = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter CustomerId");
                    int customerId= int.Parse(Console.ReadLine());
                    await Service.AddClaimAsync(claimName, date, amount, Term, customerId);
                    break;
                case "3":
                    List<Customer> customers = await Service.GetAllCustomersAsync();
                    foreach(var customer in customers)
                    {
                        Console.WriteLine($"ID: {customer.CustomerId}, Name: {customer.CustomerName}, Age: {customer.Age}");
                    }
                    break;
                case "4":
                    List<Claim> claims = await Service.GetAllClaimsAsync();
                    foreach(var claim in claims)
                    {
                        Console.WriteLine($"ID: {claim.ClaimId}, Name: {claim.ClaimName}, Date: {claim.Date}, Amount: {claim.Amount}, Term: {claim.Term}, CustomerId: {claim.CustomerId}");
                    }
                    break;
                case "5":
                    Console.WriteLine("Enter Property (Amount/Term/Age)");
                    string property = Console.ReadLine();
                    Console.WriteLine("Enter Operator GreaterThan/LesserThan/Equal");
                    string Operator = Console.ReadLine();
                    Console.WriteLine("Enter Value");
                    string Value = Console.ReadLine();
                    await Service.AddRiskRules(property, Operator, Value);
                    break;
                case "6":
                    List<RiskRule> riskRules = await Service.GetAllRiskRulesAsync();
                    foreach(var rule in riskRules)
                    {
                        Console.WriteLine($"ID: {rule.Id}, Property: {rule.RuleProperty}, Operator: {rule.RuleOperator}, Value: {rule.RuleValue}");
                    }
                    break;
                case "7":
                    List<Claim> riskyClaims = await Service.CalculateRiskScoreAsync();
                    foreach(var claim in riskyClaims)
                    {
                        Console.WriteLine($"ID: {claim.ClaimId}, Name: {claim.ClaimName}, Risk Score: {claim.RiskScore}");
                    }
                    break;
                case "8":
                    List<string,int> result=await Service.GetTop10HighAmountClaimsAsync();

            }
        }
    }
}

