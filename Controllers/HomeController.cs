using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using apimcv.Models;
using Newtonsoft.Json;

namespace apimcv.Controllers;

public class HomeController : Controller
{
    
//https://www.thesportsdb.com/api/v1/json/3/lookup_all_players.php?id=133602
    public IActionResult Index()
    {
        const string apiUrl = "https://www.thesportsdb.com/api/v1/json/3/lookup_all_players.php?id=133602";

        var client = new HttpClient();
        var response = client.GetAsync(apiUrl).Result;
        var content = response.Content.ReadAsStringAsync().Result;

        var model = JsonConvert.DeserializeObject<Root>(content);
        return View(model);

    }
}
