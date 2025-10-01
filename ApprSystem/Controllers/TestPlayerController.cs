using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using DL_ApprSystem.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ApprSystem.Controllers
{
    public class TestPlayerController : Controller
    {
        IAssessmentRepository _repoass = new AssessmentRepository();
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CheckAvaiableAssignment()
        {
            IEnumerable<AssessmentDetail> detail = _repoass.GetAllAssessment();

            DateTime today = DateTime.Today;
            bool hastodayAssessment = detail.Any(a => a.AssmtDate.Date == today && a.IsActive==true);
            if (hastodayAssessment)
            {
                return RedirectToAction("SaveCompetency",new { assementid=((AssessmentDetail)detail).AssessmentID });
            }
            else
            {
                TempData["message"] = "No assessment scheduled for today.";
            }
            return View("Index");
        }

        [HttpGet]
        public IActionResult SaveCompetency(int? assementid)
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult SaveCompetency() 
        //{
        //    return View();
        //}

        public IActionResult Complete() { 
        return View();
        }
    }
}
