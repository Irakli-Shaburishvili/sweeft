using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var service = new CountryService();
        await service.GenerateCountryDataFiles();
    }
}