using Datalayer;

namespace EntityFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Save changes <Enter>");
            
            SportsystemContext sportsystemContext = new SportsystemContext();
            sportsystemContext.Database.EnsureDeleted();
            sportsystemContext.Database.EnsureCreated();

            Console.ReadLine();
        }
    }
}
