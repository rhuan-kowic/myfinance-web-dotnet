using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using myfinance_web_dotnet_domain.Entities;
using myfinance_web_dotnet_service.Interfaces;

namespace myfinance_web_dotnet.Controllers
{
    [Route("[controller]")]
    public class PlanoContaController : Controller
    {
        private readonly ILogger<PlanoContaController> _logger;
        private readonly IPlanoContaService _planoContaService;
        public PlanoContaController(ILogger<PlanoContaController> logger, IPlanoContaService planoContaService)
        {
            _logger = logger;
            _planoContaService = planoContaService;
        }
        [HttpGet]
        [Route("Index")]
        [Route("")]
        public IActionResult Index()
        {
            var listaPlanoContas = _planoContaService.ListarRegistros();
            List<PlanoContaModel> listaPlanoContaModel = new List<PlanoContaModel>();

            foreach (var item in listaPlanoContas)
            {
                var itemPlanoConta = new PlanoContaModel()
                {
                    Id = item.Id,
                    Descricao = item.Descricao,
                    Tipo = item.Tipo
                };
                listaPlanoContaModel.Add(itemPlanoConta);
            }
            ViewBag.ListaPlanoConta = listaPlanoContaModel;
            return View();
        }
        [HttpGet("Cadastrar/{id?}")]
        public IActionResult Cadastrar(int? id)
        {
            if (id == null)
                return View();

            var planoConta = _planoContaService.RetornarRegistro(id.Value);
            var model = new PlanoContaModel()
            {
                Id = planoConta.Id,
                Descricao = planoConta.Descricao,
                Tipo = planoConta.Tipo
            };
            return View(model);
        }

        [HttpPost("Cadastrar/{id?}")]
        public IActionResult Cadastrar(PlanoContaModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var planoConta = new PlanoConta()
            {
                Id = model.Id,
                Descricao = model.Descricao,
                Tipo = model.Tipo
            };
            _planoContaService.Cadastrar(planoConta);
            return RedirectToAction("Index");
        }

        [HttpGet("Excluir/{id}")]
        public IActionResult Excluir(int id)
        {
            _planoContaService.Excluir(id);
            return RedirectToAction("Index");
        }
    }
}