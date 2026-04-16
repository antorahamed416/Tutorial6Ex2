using System.Web.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class SubjectController : Controller
    {
        // Show subject homepage
        public string Index()
        {
            return "This page to show the subject homepage";
        }

        // Show list of subjects
        public string subjects()
        {
            return "This page is to show the list of subjects that the student is enrolled in";
        }

        // Show subject code using parameter
        public string Details(string SubjectId)
        {
            return "Subject Code: " + SubjectId;
        }

        // Edit subject
        public ActionResult Edit(int SubjectId)
        {
            return RedirectToAction("Index");
        }

        // Delete subject
        public ActionResult Delete(int SubjectId)
        {
            return RedirectToAction("Index");
        }
    }
}