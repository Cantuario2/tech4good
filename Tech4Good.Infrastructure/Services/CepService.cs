using Tech4Good.Application.Interfaces;
using Tech4Good.Application.ViewModels;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace Tech4Good
{
    namespace Infrastructure
    {
        namespace Services
        {
            public class CepService : ICepService
            {
                public async Task<CEPViewModel> GetCEP(string CEP)
                {
                    using HttpClient client = new();

                    try
                    {
                        string url = $"https://viacep.com.br/ws/{CEP}/json/";
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();

                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        CEPViewModel cepJson = JsonSerializer.Deserialize<CEPViewModel>(jsonResponse)!;

                        Console.WriteLine($"CEP: {cepJson.Cep}, Logradouro: {cepJson.Logradouro}, Cidade: {cepJson.Localidade}, Estado: {cepJson.Estado}");

                        return cepJson;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erro ao obter CEP: {ex.Message}");
                    }
                    return null!;
                }
            }
        }
    }
}