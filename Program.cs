using Microsoft.Extensions.Configuration;
namespace cSharp__Flashcards;

class Program
{
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        
        string connectionString = config.GetConnectionString("DefaultConnection")!;
        Database.Initialize(connectionString);
    }
}
