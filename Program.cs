namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            book[] books = new book[3];
            double total = 0;

            for (int i = 0,i<3,i++)
            {
                Console.WriteLine($"book  { i + 1 } : ");

                Console.WriteLine("title:");
                books[i].title=Console.ReadLine();
                Console.WriteLine("author");
                books[i].title = Console.ReadLine();
                Console.WriteLine("price");
                books[i].title =  double.Parse(Console.ReadLine());
                total += books[i].price;

            }
            Console.WriteLine("\nbook title:");
            for (int i = 0; i < 3; i++) 
            {
                Console.WriteLine(books[i].title);
            }
            double avg = total / 3;
            Console.WriteLine($"average price: {avg}");
               
        }
    }
}
