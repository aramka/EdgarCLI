namespace EdgarCLI
{
    using System;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading.Tasks;
    using System.Linq;
    using System.Collections.Generic;

    class Program
    {
        private static readonly HttpClient client = new HttpClient();

        static async Task Main()
        {
            // Define your target ticker
            string ticker = "AAPL";

            await GetCikFromTickerAsync(ticker);

        }

        public static async Task GetCikFromTickerAsync(string ticker)
        {
            // 1. SEC requires a descriptive User-Agent header with an email address
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "PersonalResearchProject adjdrew@hotmail.com");


            try
            {
                // 2. Fetch the official SEC company ticker mapping dictionary
                string url = "https://www.sec.gov/files/company_tickers.json";
                string jsonString = await client.GetStringAsync(url);
                string basePath = @"C:\Users\Andrew\Development\EdgarCLI";
                File.WriteAllText($"{basePath}\\TickersToCIK.json", jsonString);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data: {ex.Message}");
            }
        }
    }

    // Model corresponding to each object structure in the SEC file
    public record CompanyEntry(
        int CikStr,
        string Ticker,
        string Title
    );

}
