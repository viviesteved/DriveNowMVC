using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace DriveNow.MVC.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LocacoesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Nova()
        {
            var model = new LocacaoViewModel
            {
                DataRetirada = DateTime.Today,
                DataDevolucao = DateTime.Today.AddDays(1)
            };

            await CarregarListas(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Nova(LocacaoViewModel model)
        {
            await CarregarListas(model);

            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("DriveNowAPI");

            var locacao = new
            {
                clienteId = model.ClienteId,
                veiculoId = model.VeiculoId,
                dataRetirada = model.DataRetirada,
                dataDevolucao = model.DataDevolucao,
                valorTotal = 0
            };

            var json = JsonSerializer.Serialize(locacao);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/locacoes", content);

            if (response.IsSuccessStatusCode)
            {
                var novoModel = new LocacaoViewModel
                {
                    DataRetirada = DateTime.Today,
                    DataDevolucao = DateTime.Today.AddDays(1),
                    MensagemSucesso = "Locação cadastrada com sucesso."
                };

                await CarregarListas(novoModel);
                return View(novoModel);
            }

            model.MensagemErro = await response.Content.ReadAsStringAsync();
            return View(model);
        }

        private async Task CarregarListas(LocacaoViewModel model)
        {
            var client = _httpClientFactory.CreateClient("DriveNowAPI");

            var clientesResponse = await client.GetAsync("api/clientes");
            var veiculosResponse = await client.GetAsync("api/veiculos");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            if (clientesResponse.IsSuccessStatusCode)
            {
                var clientesJson = await clientesResponse.Content.ReadAsStringAsync();
                var clientes = JsonSerializer.Deserialize<List<ClienteViewModel>>(clientesJson, options);

                if (clientes != null)
                    model.Clientes = clientes;
            }

            if (veiculosResponse.IsSuccessStatusCode)
            {
                var veiculosJson = await veiculosResponse.Content.ReadAsStringAsync();
                var veiculos = JsonSerializer.Deserialize<List<VeiculoViewModel>>(veiculosJson, options);

                if (veiculos != null)
                    model.Veiculos = veiculos;
            }
        }
    }
}