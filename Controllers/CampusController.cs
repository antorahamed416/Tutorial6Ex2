using System.Web.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class CampusController : Controller
    {
        public string Overview()
        {
            return "This page shows an overview about the campus.";
        }

        public string Locations()
        {
            return "Our campuses are located in Sydney, Melbourne, and Brisbane.";
        }
    }
}