using LojaEcomerce.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LojaEcomerce.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly IProdutoRepositorio _produtorepositorio;

        public ProdutoController(IProdutoRepositorio produtoRepositorio)
        {
            _produtorepositorio = produtoRepositorio;
        }

        public IActionResult Index()
        {
            var produtos = _produtorepositorio.ListarTodos();
            return View(produtos);
        }
    }
}
