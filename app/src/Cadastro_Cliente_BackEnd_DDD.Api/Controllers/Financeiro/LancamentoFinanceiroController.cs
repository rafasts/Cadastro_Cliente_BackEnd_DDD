using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Cadastro_Cliente_BackEnd_DDD.Api.Controllers.Financeiro
{
    [Route("[controller]")]
    public class LancamentoFinanceiroController : Controller
    {
        private readonly ILogger<LancamentoFinanceiroController> _logger;

        public LancamentoFinanceiroController(ILogger<LancamentoFinanceiroController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}