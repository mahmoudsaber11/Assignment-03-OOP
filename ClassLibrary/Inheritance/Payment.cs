using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Inheritance
{
    public class Payment
    {
        public decimal Amount {  get; set; }
        public Payment (decimal amount)
        {
            Amount = amount;
        }
        public virtual bool Validate()
        {
            if (Amount > 0)
            {
                Console.WriteLine($"Amount = {Amount}");
                return true;
            }
            else
            {
                Console.WriteLine("Invalid amount.");
                return false;
            }

        }
        public virtual void ProcessPayment()
        {
            Console.WriteLine($"generic processing payment of {Amount}");
        }
    }

    public class CreditCardPayment : Payment
    {
        public string? CardNumber { get; set; }
        public CreditCardPayment(decimal amount, string cardNumber) : base(amount)
        {
            CardNumber = cardNumber;
        }
        public override bool Validate()
        {
          bool valid = base.Validate();
            if (string.IsNullOrEmpty(CardNumber) || CardNumber.Length < 12)
            {
                Console.WriteLine("Invalid Card Number");
            }
             
                return valid && CardNumber != null;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("charging the card");
        }
    }

    public class PayPalPayment : Payment
    {
        public string? Email { get; set; }
        public PayPalPayment (decimal amount, string email) : base(amount)
            { Email = email; }

        public override bool Validate()
        {
            bool valid = base.Validate();
            bool emailValid = !string.IsNullOrWhiteSpace(Email) && Email.Contains("@");

            if (!emailValid)
            {
                Console.WriteLine("Invalid PayPal Email");
            }
            return valid && emailValid;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("processing via PayPal");
        }


        }

    public class CashOnDeliveryPayment : Payment
    {
        public string? Address { get; set; }

        public CashOnDeliveryPayment (decimal amount, string address) : base(amount)
            { Address = address; }

        public override bool Validate()
        {
            bool vaild = base.Validate();
            if (string.IsNullOrWhiteSpace(Address))
            {
                Console.WriteLine("Address must not be empty");
            }

            return vaild && Address != null;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("that cash will be collected on delivery");
        }
    }
    }
