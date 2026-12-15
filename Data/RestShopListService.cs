using System.Net;
using System.Net.Http.Json;
using NituiAndreiLab7.Models;

namespace NituiAndreiLab7.Data;

public class RestShopListService : IShopListService
{
    private readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists") ?? [];
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        string encodedText = Uri.EscapeDataString(text);
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={encodedText}") ?? [];
    }

    public async Task SaveShopListAsync(ShopList slist)
    {
        using HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            string message = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(message, null, response.StatusCode);
        }

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShopListAsync(ShopList slist)
    {
        using HttpResponseMessage response =
            await client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }
}
