using DemoSession07Demo;
using System.Security.Cryptography;     

namespace DemoSession07
{
    public class Program
    {
        static void Main(string[] args)
        {

        //    List<IPaymentMethod> Payments = new List<IPaymentMethod>
        //    {
        //       new CreditCardPayment
        //       {
        //           CardNumber = "1234-5678-9876-5432",
        //           CardHolderName = "Ahmed",
        //           ExpiryDate = new DateTime(2025, 12, 31)
        //       },
        //       new PayPalPayment
        //       { Email = "user@example.com",
        //         Password = "mypassword"
        //       },
        //        new CreditCardPayment
        //        {
        //             CardNumber = "9876-5432-1234-5678",
        //             CardHolderName = "Fatma",
        //             ExpiryDate = new DateTime(2024, 6, 30)
        //        }
        //    };

        //    foreach (var paymentMethod in Payments)
        //    {
        //        if (paymentMethod.VaildatePaymentDetils())
        //        {
        //            paymentMethod.Pay(100.00m);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Invalid payment details.");
        //        }
        //    }

            List<Shape> shapes = new List<Shape>
            {
                new Rectangle(5, 10),
                new Circle(7)
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"Shape: {shape.Name}");
                Console.WriteLine($"Area: {shape.GetArea()}");
                Console.WriteLine($"Perimeter: {shape.GetPerimeter()}");
                Console.WriteLine();
            }

        }
    }
}
