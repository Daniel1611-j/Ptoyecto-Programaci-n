using System.Web.Mvc;
using Proyecto_Programación.Models;

namespace Proyecto_Programación.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();

        public ActionResult Index()
        {
            return View(usuarioDAO.Listar());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            usuarioDAO.Insertar(usuario);
            TempData["Mensaje"] = "Usuario agregado correctamente.";

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            Usuario usuario = usuarioDAO.ObtenerPorId(id);

            if (usuario == null)
            {
                return HttpNotFound();
            }

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            usuarioDAO.Modificar(usuario);
            TempData["Mensaje"] = "Usuario modificado correctamente.";

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            Usuario usuario = usuarioDAO.ObtenerPorId(id);

            if (usuario == null)
            {
                return HttpNotFound();
            }

            return View(usuario);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmarEliminar(int id)
        {
            usuarioDAO.Eliminar(id);
            TempData["Mensaje"] = "Usuario eliminado correctamente.";

            return RedirectToAction("Index");
        }
    }
}