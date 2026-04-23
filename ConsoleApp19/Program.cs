namespace ConsoleApp19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            Console.WriteLine("Database created successfully!");
            Console.WriteLine($"Books count: {context.Books.Count()}");
        }
    }
}
