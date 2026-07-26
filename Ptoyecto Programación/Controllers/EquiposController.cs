using System.Web.Mvc;
using Proyecto_Programación.Models;

namespace Proyecto_Programación.Controllers
{
    public class EquiposController : Controller
    {
        EquipoDAO equipoDAO = new EquipoDAO();

        public ActionResult Index()
        {
            return View(equipoDAO.Listar());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                equipoDAO.Insertar(equipo);
                return RedirectToAction("Index");
            }

            return View(equipo);
        }

        public ActionResult Edit(int id)
        {
            Equipo equipo = equipoDAO.ObtenerPorId(id);
            return View(equipo);
        }

        [HttpPost]
        public ActionResult Edit(Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                equipoDAO.Modificar(equipo);
                return RedirectToAction("Index");
            }

            return View(equipo);
        }

        public ActionResult Delete(int id)
        {
            Equipo equipo = equipoDAO.ObtenerPorId(id);
            return View(equipo);
        }

        [HttpPost]
        [ActionName("Delete")]
        public ActionResult ConfirmarEliminar(int id)
        {
            equipoDAO.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}