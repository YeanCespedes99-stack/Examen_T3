using System.Web.Mvc;
using Examen_T3.DAO;
using Examen_T3.Entity;

namespace Examen_T3.Web.Controllers
{
    public class HerramientaController : Controller
    {
        private readonly HerramientaDAO herramientaDAO = new HerramientaDAO();
        private readonly CategoriaDAO categoriaDAO = new CategoriaDAO();

        // GET: /Herramienta
        public ActionResult Index()
        {
            var listado = herramientaDAO.Listado();
            return View(listado);
        }

        // GET: /Herramienta/Agregar
        public ActionResult Agregar()
        {
            ViewBag.categorias = new SelectList(categoriaDAO.Listado(), "IdCategoria", "NombreCategoria");
            return View(new Herramienta());
        }

        // POST: /Herramienta/Agregar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Agregar(Herramienta h)
        {
            ViewBag.categorias = new SelectList(categoriaDAO.Listado(), "IdCategoria", "NombreCategoria", h.idcategoria);
            if (!ModelState.IsValid) return View(h);

            TempData["msg"] = herramientaDAO.Agregar(h);
            return RedirectToAction("Index");
        }

        // GET: /Herramienta/Editar/H000001
        public ActionResult Editar(string id)
        {
            var h = herramientaDAO.BuscarPorId(id);
            if (h == null) return HttpNotFound();

            ViewBag.categorias = new SelectList(categoriaDAO.Listado(), "IdCategoria", "NombreCategoria", h.idcategoria);
            return View(h);
        }

        // POST: /Herramienta/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Herramienta h)
        {
            ViewBag.categorias = new SelectList(categoriaDAO.Listado(), "IdCategoria", "NombreCategoria", h.idcategoria);
            if (!ModelState.IsValid) return View(h);

            TempData["msg"] = herramientaDAO.Actualizar(h);
            return RedirectToAction("Index");
        }
    }
}
