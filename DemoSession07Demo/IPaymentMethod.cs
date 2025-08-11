using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession07Demo
{
    //public interface IPaymentMethod
    //{
    //    void Pay(decimal amount);

    //    bool VaildatePaymentDetils();
    //}
   

    //public class CreditCardPayment : IPaymentMethod
    //{
    //    public string CardNumber { get; set; }

    //    public string CardHolderName { get; set; }

    //    public DateTime ExpiryDate { get; set; }


    //    public bool VaildatePaymentDetils()
    //    {
            
    //        return !string.IsNullOrEmpty(CardNumber) && 
    //               !string.IsNullOrEmpty(CardHolderName) && 
    //               ExpiryDate > DateTime.Now;
    //    }
         
    //    public void Pay(decimal amount)
    //    {
    //        Console.WriteLine($"Paid {amount:C} using Credit Card: {CardNumber}");
    //    }
    //}

    // public class PayPalPayment : IPaymentMethod
    //{
    //    public string Email { get; set; }
    //    public string Password { get; set; }

    //    public bool VaildatePaymentDetils()
    //    {
    //        return !string.IsNullOrEmpty(Email) && 
    //               !string.IsNullOrEmpty(Password);
    //    }

    //    public void Pay(decimal amount)
    //    {
    //        Console.WriteLine($"Paid {amount:C} using PayPal: {Email}");
    //    }
    // }



}
