namespace Getting_information_from_the_User
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("what is your firstname?");
            String firstname = Console.ReadLine();
            Console.WriteLine("what is your lastname?");
           String lastname= Console.ReadLine();
            Console.WriteLine("what is your number?");
            Console.ReadLine();
            Console.WriteLine("what is your nationali code?");
            Console.ReadLine();
            Console.WriteLine("thanks" + " " + firstname+lastname);
            Console.ReadLine();
            DateTime dateTime = DateTime.Now;
            Console.WriteLine("");
        }
    }
}