using ClassLibrary;
using ClassLibrary.Inheritance;
using static ClassLibrary.Inheritance.User;

namespace Assignment_03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part01
            //Q(1)
            /*
            Calculator calculator = new Calculator();
           var  x=  calculator.Add(10, 20);
           var y = calculator.Add(20, 30,40);
           var z = calculator.Add(20.5, 25.5);
            Console.WriteLine($" X = {x} , Y = {y} , Z = {z}");
            
            //Q(2)
            Rectangle rectangle = new Rectangle();

            Rectangle rectangle1 = new Rectangle(10,20);

            Rectangle rectangle2 = new Rectangle(10);

            Console.WriteLine(rectangle);
            Console.WriteLine(rectangle1);
            Console.WriteLine(rectangle2);
            

            
            Complex c1 = new Complex(10, 20);
            Complex c2 = new Complex(5, 10);

            Complex c3 = c1 + c2;
            Complex c4 = c1 - c2;

            Console.WriteLine(c3);
            Console.WriteLine(c4);
            
            //Q(4)
            Manager manager = new Manager();
            manager.Print();
            

            //Q(5)

            BaseClass obj1 = new DerivedClass1();
            obj1.DisplayMessage(); // هيجبلك الرساله بتاعت DerivedClass1 
            BaseClass obj2 = new DerivedClass2();
            obj2.DisplayMessage(); // هيجبلك الرساله بتاعت BaseClass عشان هنا معملش override

            DerivedClass2 obj3 = new DerivedClass2();
            obj3.DisplayMessage(); // هيجبلك الرساله بتاعت DerivedClass2

            
            //Part02
            Duration D1 = new Duration(1, 10, 15);
            Console.WriteLine(D1);
            Duration D2 = new Duration(3600);
            Console.WriteLine(D2);
            Duration D3 = new Duration(7800);
            Console.WriteLine(D3);
            Duration D4 = new Duration(666);
            Console.WriteLine(D4);

            D3 = D1 + D2;
            Console.WriteLine($"D1 + D2 = {D3}");
            D3 = D1 + 7800;
            Console.WriteLine($"D1 + int = {D3}");
            D3 = 666 + D3;
            Console.WriteLine($"666 + D3 = {D3}");
            D3 = ++D1;
            Console.WriteLine($" ++D1 ={D3}");
            D3 = --D2;
            Console.WriteLine($" --D2 ={D3}");
            D1 = D1 - D2;
            Console.WriteLine($"D1-D2 = {D1}");

            if (D1 > D2)
                Console.WriteLine("D1 is longer than D2");

            if (D1 < D2)
                Console.WriteLine("D1 is shorter or equal to D2");
            
            //Part03
            User user = new User()
            {
                ID = 1,
                FullName = "mahmoud saber",
                Email = "Test@gmail.com",
                Password = "Test",
            };
            UserDTO dto = user.ToDTO();
            Console.WriteLine($"Id: {dto.ID}, FullName: {dto.FullName}, Email: {dto.Email}");

            UserDTO newDTO = new UserDTO
            {
                ID = 1,
                FullName = "ali ebrahiem",
                Email = "dfdsfds@gmail.com"

            };
            User user1 = newDTO.ToUser();
            Console.WriteLine($"Id: {user1.ID}, FullName: {user1.FullName}, Email: {user1.Email}, Password: {user1.Password}, SecurityStamp: {user1.SecurityStamp}");
            */
            //Part 2:
            Payment[] payments = new Payment[] {
             new CreditCardPayment(100, "1234-5678-9012"),
            new CreditCardPayment(50, "123"),
            new PayPalPayment(75, "customer@example.com"),
            new PayPalPayment(20, "invalidEmail"),
            new CashOnDeliveryPayment(120, "123 Main Street"),
            new CashOnDeliveryPayment(90, "")
            };

            foreach (var payment in payments)
            {
                Console.WriteLine("---- New Payment ----");
                if (payment.Validate())
                {
                    payment.ProcessPayment();
                }
                else {
                    Console.WriteLine("❌Payment failed validation.");
                        }
            }

                

        }
    }
}
