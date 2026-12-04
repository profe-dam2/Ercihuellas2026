using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Collections;
using Ercihuellas.Models;

namespace Ercihuellas.Services;

public class N8NService
{
    private string url = "http://192.168.29.12:11000/webhook";

    public async Task<AvaloniaList<string>> ObtenerRazas()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<string>>(url + "/razas");
    }
    
    public async Task<AvaloniaList<Animal>> ObtenerAnimales()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Animal>>(url + "/animales");
    }
}