namespace Getting_information_from_the_User
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("what is your firstname?");
            String firstname = Console.ReadLine();
            Console.WriteLine("what is your lastname?");
            String lastname = Console.ReadLine();
            Console.WriteLine("what is your number?");
            Console.ReadLine();
            Console.WriteLine("what is your nationali code?");
            Console.ReadLine();
            Console.WriteLine("thanks" + " " + firstname + lastname);
            DateTime dateTime = DateTime.Now;


            { //Smaller to bigger
                int num1 = 213;
                long number2 = num1;

                long number3 = 122;
                int num4 = (int)number3;
            }
            {
                Console.WriteLine("enter the first number");
                int num1 = int.Parse(Console.ReadLine());


                Console.WriteLine("enter the second number");
                int num2 = int.Parse(Console.ReadLine());

  
               
                Console.WriteLine(num1 + num2);
                Console.ReadLine();
                Console.WriteLine(num1 * num2);
                Console.ReadLine();
                Console.WriteLine(num1 / num2);
                Console.ReadLine();
                Console.WriteLine(num1 % num2);
                Console.ReadLine();
                Console.WriteLine(num1 - num2);
                Console.ReadLine();
            }
            { //if AND else

                Console.WriteLine("enter the first number");
                int num1 = int.Parse(Console.ReadLine());


                Console.WriteLine("enter the second number");
                int num2 = int.Parse(Console.ReadLine());

                if (num1 > num2) ;
                Console.WriteLine("num1 iis bigger num2");









            }

            
               
              



                






         
        }
    }
}