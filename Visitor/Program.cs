using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;

namespace Visitor
{
    public interface IShippingVisitor
    {
        decimal Visit(Electronic product);
        decimal Visit(Furniture product);
        decimal Visit(Perishable product);
    }

    public interface IProduct
    {
        decimal Weight {get;}
        decimal Accept(IShippingVisitor visitor);
    }

    public class Electronic : IProduct
    {
        public decimal Weight {set; get;}
        public decimal BatteryCapability {set; get;}

        public decimal Accept(IShippingVisitor visitor)
        {
            return visitor.Visit(this);
        }
    }

    public class Furniture : IProduct
    {
        public decimal Weight {set; get;}
        public decimal Width {set; get;}
        public decimal Height {set; get;}

        public decimal Accept(IShippingVisitor visitor)
        {
            return visitor.Visit(this);
        }
    }

    public class Perishable : IProduct
    {
        public decimal Weight {set; get;}
        public string Material {set; get;}

        public decimal Accept(IShippingVisitor visitor)
        {
            return visitor.Visit(this);
        }
    }

    public class StandardShippingVisitor : IShippingVisitor
    {
        public decimal Visit(Electronic product)
        {
            return (product.Weight*10);
        }

        public decimal Visit(Furniture product)
        {
            return (product.Height * product.Width)+ (product.Weight*10);
        }

        public decimal Visit(Perishable product)
        {
            return (product.Weight*20);
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            var cart = new List<IProduct>
            {
              new Electronic {Weight = 2, BatteryCapability = 2000},
              new Furniture {Weight = 2, Height = 1, Width = 3},
              new Perishable {Weight = 3, Material = "glass"}
            };

            var shippingCalculator = new StandardShippingVisitor();
            decimal totalCost = 0;

            foreach (var item in cart)
            {
                totalCost += item.Accept(shippingCalculator);
            }

            Console.WriteLine($"{totalCost}");
        }
    }
}