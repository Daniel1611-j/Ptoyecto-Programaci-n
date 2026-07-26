using System.Web.Mvc;
using Proyecto_Programación.Models;

namespace Proyecto_Programación.Controllers
{
    public class TecnicosController : Controller
    {
        TecnicoDAO tecnicoDAO = new TecnicoDAO();

        public ActionResult Index()
        {
            return View(tecnicoDAO.Listar());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Tecnico tecnico)
        {
            if (ModelState.IsValid)
            {
                tecnicoDAO.Insertar(tecnico);
                return RedirectToAction("Index");
            }

            return View(tecnico);
        }

        public ActionResult Edit(int id)
        {
            Tecnico tecnico = tecnicoDAO.ObtenerPorId(id);
            return View(tecnico);
        }

        [HttpPost]
        public ActionResult Edit(Tecnico tecnico)
        {
            if (ModelState.IsValid)
            {
                tecnicoDAO.Modificar(tecnico);
                return RedirectToAction("Index");
            }

            return View(tecnico);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Tecnico tecnico = tecnicoDAO.ObtenerPorId(id.Value);
            return View(tecnico);
        }

        [HttpPost]
        [ActionName("Delete")]
        public ActionResult ConfirmarEliminar(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            tecnicoDAO.Eliminar(id.Value);
            return RedirectToAction("Index");
        }
    }
}