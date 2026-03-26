using System.Diagnostics;
using System.Text.Json;

namespace PobieranieKursuZNBPAPI
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            GettingSingleRates();
            GettingMultipleRates();
        }

        public class NbpRateResponse
        {
            public string Table { get; set; }
            public string Currency { get; set; }
            public string Code { get; set; }
            public List<ExchangeRate> Rates { get; set; }
        }

        public class ExchangeRate
        {
            public string No { get; set; }
            public string EffectiveDate { get; set; }
            public double Mid { get; set; }
        }

        public class CurrencyService
        {
            HttpClient _client;
            JsonSerializerOptions _options;
            private const string BaseUrl = " https://api.nbp.pl/api/exchangerates/rates/a/{0}/?format=json";
            public CurrencyService()
            {
                _client = new HttpClient();
                _options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                };
            }

            public async Task<double> GetRateAsync(string code)
            {
                /************************
                nazwa funkcji: GetRateAsync
                opis funkcji: pobiera średni kurs waluty
                parametry: code - kod waluty
                zwracany typ i opis: Task<double> - średni kurs waluty
                autor: E.P.
                ************************/

                Uri uri = new Uri(string.Format(BaseUrl, code.ToLower()));

                try
                {
                    HttpResponseMessage response = await _client.GetAsync(uri);
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        NbpRateResponse rate = JsonSerializer.Deserialize<NbpRateResponse>(content, _options);
                        if (rate != null)
                        {
                            ExchangeRate exchangeRate = rate.Rates[0];
                            return exchangeRate.Mid;
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"Błąd API NBP. Kod: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Błąd pobierania kursu: {ex.Message}");
                }

                return 0;
            }

            public async Task<Dictionary<string, double>> GetMultipleRatesAsync(List<string> codes)
            {
                /************************
                nazwa funkcji: GetMultipleRatesAsync
                opis funkcji: pobiera średnie kursy walut
                parametry: codes - lista kodów walut
                zwracany typ i opis: Task<Dictionary<string, double>> - słownik średnich kursów walut
                autor: E.P.
                ************************/

                var dictionary = new Dictionary<string, double>();

                foreach (string code in codes)
                {
                    Uri uri = new Uri(string.Format(BaseUrl, code.ToLower()));

                    try
                    {
                        HttpResponseMessage response = await _client.GetAsync(uri);
                        if (response.IsSuccessStatusCode)
                        {
                            string content = await response.Content.ReadAsStringAsync();
                            NbpRateResponse rate = JsonSerializer.Deserialize<NbpRateResponse>(content, _options);
                            if (rate != null)
                            {
                                ExchangeRate exchangeRate = rate.Rates[0];
                                dictionary.Add(code, exchangeRate.Mid);
                            }
                        }
                        else
                        {
                            Debug.WriteLine($"Błąd API NBP. Kod: {response.StatusCode}");
                            dictionary.Add(code, 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Błąd pobierania kursu: {ex.Message}");
                        dictionary.Add(code, 0);
                    }
                }

                return dictionary;
            }
        }

        public async void GettingSingleRates()
        {
            /************************
            nazwa funkcji: GettingSingleRates
            opis funkcji: wypisuje aktualne kursy USD i EUR do debuggera
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

            var currencyService = new CurrencyService();

            double usdRate = await currencyService.GetRateAsync("USD");
            Debug.WriteLine("USD: " + usdRate.ToString()+" PLN");

            double eurRate = await currencyService.GetRateAsync("eur");
            Debug.WriteLine("EUR: " + eurRate.ToString()+" PLN");
        }
        public async void GettingMultipleRates()
        {
            /************************
            nazwa funkcji: GettingMultipleRates
            opis funkcji: wypisuje aktualne kursy USD, EUR, GPB i CHF do debuggera
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

            var currencyService = new CurrencyService();

            var rates = await currencyService.GetMultipleRatesAsync(new List<string> { "USD", "EUR", "GBP", "CHF" });
            foreach( var rate in rates)
            {
                Debug.WriteLine(rate.Key+": "+rate.Value+" PLN");
            }
        }

    }
}
