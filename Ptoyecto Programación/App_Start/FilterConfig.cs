using System.Web;
using System.Web.Mvc;

namespace Ptoyecto_Programación
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
