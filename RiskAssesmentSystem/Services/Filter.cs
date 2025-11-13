using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using RiskAssesmentSystem.Data;
using RiskAssesmentSystem.Models;

namespace RiskAssesmentSystem.Services
{
   public class Filter
    {
        public Func<Claim,bool> RiskAssesser(string Property, string Operator, string Value)
        {
            var param = Expression.Parameter(typeof(Claim), "c");
            var property = Expression.Property(param, Property);
            var value = Expression.Constant(Convert.ChangeType(Value, property.Type));
            var Operation = Operator switch 
            {
               "GreaterThan"=>Expression.GreaterThan(property, value),
            "LessThan"=>Expression.LessThan(property, value),
            "Equal"=>Expression.Equal(property, value),
                _ => throw new NotSupportedException($"Operator '{Operator}' is not supported.")
            };
            return Expression.Lambda<Func<Claim, bool>>(Operation, param).Compile();
        }
    }
}
