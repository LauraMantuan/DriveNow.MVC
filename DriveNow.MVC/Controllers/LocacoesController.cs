using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;


//ALERTA!!! Aqui tem muito chatgpt!! Na próxima aula eu mudo bonitinho,
//mas como eu to sem tempo, vai assim msm :)
namespace DriveNow.MVC.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LocacoesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("API");

            var locacoes = await client.GetFromJsonAsync<List<Locacao>>("api/locacoes");

            return View(locacoes);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> CriarLocacao(Locacao locacao)
        {
            var client = _httpClientFactory.CreateClient("API");

            if (!ModelState.IsValid)
            {
                await CarregarDadosAsync(client);
                return View(locacao);
            }

            var response = await client.PostAsJsonAsync("api/locacoes", locacao);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Erro = "Veículo indisponível ou dados inválidos";

                await CarregarDadosAsync(client); 
                return View(locacao);
            }
            
            return RedirectToAction(nameof(CriarLocacao));
        }

  
        private async Task<ViewResult> CarregarDadosAsync(HttpClient client)
        {
            ViewBag.Clientes = await client.GetFromJsonAsync<List<Cliente>>("api/clientes");
            ViewBag.Veiculos = await client.GetFromJsonAsync<List<Veiculo>>("api/veiculos");
            ViewBag.Agencias = await client.GetFromJsonAsync<List<Agencia>>("api/agencias");

            return View(client);

        }

        [HttpPost]
        public async Task<IActionResult> EditarLocacao(int id, Locacao locacao)
        {
            var client = _httpClientFactory.CreateClient("API");

            if (id != locacao.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await CarregarDadosAsync(client);
                return View(locacao);
            }

            var response = await client.PutAsJsonAsync($"api/locacoes/{id}", locacao);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Erro = "Erro ao editar locação";

                await CarregarDadosAsync(client);
                return View(locacao);
            }

            return RedirectToAction(nameof(CriarLocacao));
        }

        public async Task<IActionResult> DeletarLocacao(int id)
        {
            var client = _httpClientFactory.CreateClient("API");

            var locacao = await client.GetFromJsonAsync<Locacao>($"api/locacoes/{id}");

            return View(locacao);
        }

        [HttpPost]
        public async Task<IActionResult> DeletarLocacaoConfirmado(int id)
        {
            var client = _httpClientFactory.CreateClient("API");

            var response = await client.DeleteAsync($"api/locacoes/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Erro = "Erro ao deletar locação";
                return RedirectToAction(nameof(DeletarLocacao), new { id });
            }

            return RedirectToAction(nameof(CriarLocacao));
        }
    }
}
