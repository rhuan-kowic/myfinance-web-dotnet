using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using myfinance_web_dotnet.Models;
using myfinance_web_dotnet_domain.Entities;
using myfinance_web_dotnet_service.Interfaces;


namespace myfinance_web_dotnet.Controllers
{
    [Route("[controller]")]
    public class TransacaoController : Controller
    {
        private readonly ILogger<TransacaoController> _logger;
        private readonly ITransacaoService _transacaoService;
        private readonly IPlanoContaService _planoContaService;
        public TransacaoController(ILogger<TransacaoController> logger, ITransacaoService transacaoService, IPlanoContaService planoContaService)
        {
            _logger = logger;
            _transacaoService = transacaoService;
            _planoContaService = planoContaService;
        }

        private void CarregarPlanoContas()
        {
            var listaPlanoContas = _planoContaService.ListarRegistros();
            ViewBag.ListaPlanoContas = new SelectList(listaPlanoContas, "Id", "Descricao");
        }

        [HttpGet]
        [Route("Index")]
        [Route("")]
        public IActionResult Index()
        {
            var listaTransacoes = _transacaoService.ListarRegistros();
            List<TransacaoModel> listaTransacaoModel = new List<TransacaoModel>();

            foreach (var item in listaTransacoes)
            {
                var itemTransacao = new TransacaoModel()
                {
                    Id = item.Id,
                    Historico = item.Historico,
                    Data = item.Data,
                    Valor = item.Valor,
                    PlanoContaId = item.PlanoContaId,
                    PlanoConta = item.PlanoConta
                };
                listaTransacaoModel.Add(itemTransacao);
            }
            ViewBag.ListaTransacoes = listaTransacaoModel;
            return View();
        }
        [HttpGet("Cadastrar/{id?}")]
        public IActionResult Cadastrar(int? id)
        {
            CarregarPlanoContas();
            if (id == null)
                return View(new TransacaoModel() { Data = DateTime.Today });

            var transacao = _transacaoService.RetornarRegistro(id.Value);
            var model = new TransacaoModel()
            {
                Id = transacao.Id,
                Historico = transacao.Historico,
                Data = transacao.Data,
                Valor = transacao.Valor,
                PlanoContaId = transacao.PlanoContaId,
                PlanoConta = transacao.PlanoConta
            };
            return View(model);
        }

        [HttpPost("Cadastrar/{id?}")]
        public IActionResult Cadastrar(TransacaoModel model)
        {
            if (!ModelState.IsValid)
            {
                CarregarPlanoContas();
                return View(model);
            }
            var transacao = new Transacao()
            {
                Id = model.Id,
                Historico = model.Historico,
                Data = model.Data,
                Valor = model.Valor,
                PlanoContaId = model.PlanoContaId
            };
            _transacaoService.Cadastrar(transacao);
            return RedirectToAction("Index");
        }

        [HttpGet("Excluir/{id}")]
        public IActionResult Excluir(int id)
        {
            _transacaoService.Excluir(id);
            return RedirectToAction("Index");
        }
    }
}