using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Web.DataBase;
using Web.Models;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public async Task<JsonResult> Ins_Usuarios(Usuarios obj)
        {
            if (obj.NumeroDocumento <= 0)
                return Json(new { success = false, message = "Debe registrar Identificación, revise" }, JsonRequestBehavior.AllowGet);

            try
            {
                var retorno = await new DbGestionUsers().Ins_Usuarios(obj);

                return Json(new
                {
                    success = !retorno.Mensage.StartsWith("ERROR"),
                    mensaje = retorno.Mensage
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error: no es posible guardar, revise " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> Con_Usuario(long numeroDocumento)

        {
            if (string.IsNullOrEmpty(numeroDocumento.ToString()))
                return Json(new { success = false, message = "Debe enviar número de documento" }, JsonRequestBehavior.AllowGet);

            try
            {
                var usuario = await new DbGestionUsers().Con_Usuario(numeroDocumento);

                if (usuario == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Usuario no encontrado"
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    success = true,
                    data = usuario
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error al consultar: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> Del_Usuario(long numeroDocumento)

        {
            if (numeroDocumento <= 0)
                return Json(new { success = false, message = "ID inválido" }, JsonRequestBehavior.AllowGet);

            try
            {
                var retorno = await new DbGestionUsers().Del_Usuario(numeroDocumento);

                return Json(new
                {
                    success = !retorno.Mensage.StartsWith("ERROR"),
                    mensaje = retorno.Mensage
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error al eliminar: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}