using _8.ApiClients;

public class CountryService
{
    private readonly ApiClient _apiClient;
    public CountryService()
    {
        _apiClient = new ApiClient("https://restcountries.com/v3.1");
    }

    public async Task GenerateCountryDataFiles()
    {
        string endpoint = "all?fields=name,subregion,region,latlng,area,population";

       var countries = await _apiClient.GetAsync<List<Country>>(endpoint);

        foreach (var country in countries)
        {
            try
            {
                string fileName = $"{SanitizeFileName(country.Name.Common)}.txt";

                string content =
                    $"Region: {country.Region}\n" +
                    $"Subregion: {country.Subregion}\n" +
                    $"LatLng: {string.Join(", ", country.Latlng ?? new List<double>())}\n" +
                    $"Area: {country.Area}\n" +
                    $"Population: {country.Population}";
                if (!Directory.Exists("Files")) { Directory.CreateDirectory("Files"); }

                await File.WriteAllTextAsync(Path.Combine("Files",fileName), content); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing file for {country?.Name?.Common}: {ex.Message}");
            }
        }

        Console.WriteLine("Files generated successfully!");
    }

    private string SanitizeFileName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        return name;
    }
}
