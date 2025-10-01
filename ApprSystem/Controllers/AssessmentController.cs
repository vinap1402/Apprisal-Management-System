using ApprSystem_Utility;
using BL_ApprSystem;
using DL_ApprSystem.Abstract;
using DL_ApprSystem.DB_Utility;
using DL_ApprSystem.Model;
using DL_ApprSystem.Model.ViewModel;
using DL_ApprSystem.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.CompilerServices;


namespace ApprSystem.Controllers
{
    public class AssessmentController : Controller
    {
        IAssessmentRepository _repo = new AssessmentRepository();
        AssessmentBussiness _bussiness = new AssessmentBussiness();

        #region Assessment

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [CustomAuthorize(UserRoles.SME,UserRoles.Admin)]
        public IActionResult CreateAssessment(int? assessmentid)
        {
            var assessmentList = _repo.GetAllAssessment();
            AssessmentDetail detail = new AssessmentDetail();
            if (assessmentid.HasValue)
            {
                detail = _repo.GetAssessmentById(assessmentid.Value);
            }
            var model = new AssessmentDetailViewModel
            {
                assessmentDetail = detail,
                assessmentlist = assessmentList
            };
            return View(model);
        }

        [HttpPost]
        [CustomAuthorize(UserRoles.SME, UserRoles.Admin)]
        public IActionResult CreateAssessment(AssessmentDetailViewModel assessment)
        {
            string msg = string.Empty;
            try
            {
                var assessmentdetail = assessment.assessmentDetail;
                if (!ModelState.IsValid)
                {
                    // Repopulate the assessment list before returning the view
                    assessment.assessmentlist = _repo.GetAllAssessment();

                    //return View(assessment);
                }

                if (assessmentdetail.AssessmentID == 0)
                {
                    //save
                    //if (ModelState.IsValid) //check on this
                    //{
                    assessmentdetail.CreatedOn = DateTime.Now;
                    assessmentdetail.CreatedBy = HttpContext.Session.GetString("UserId");
                    msg = _bussiness.CreateAssessmentBL(assessmentdetail);
                    if (msg == "success")
                    {
                        TempData["Success"] = "Assessment created Successfully!!";
                    }
                    else
                    {
                        TempData["Success"] = "Error while creating Assessment, Please try after some time!!";
                    }
                    //}
                }
                else
                {
                    //update
                    assessmentdetail.LastModifiedOn = DateTime.Now;
                    assessmentdetail.LastModifiedBy = HttpContext.Session.GetString("UserId");
                    msg = _bussiness.UpdateAssessmentBL(assessmentdetail);
                    if (msg == "success")
                    {
                        TempData["Success"] = "Assessment updated Successfully!!";
                    }
                    else
                    {
                        TempData["Success"] = "Error while updating Assessment, Please try after some time!!";
                    }
                }
                return RedirectToAction("CreateAssessment");
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                ViewBag.Error = "Error: Something went wrong!";
            }
            return View(assessment);
        }

        [HttpGet]
        [CustomAuthorize(UserRoles.SME, UserRoles.Admin)]
        public IActionResult CreateContent(int? CSID)
        {
            var casestudyList = _repo.GetAllCaseStudy();
            CaseStudySolutionDetail casedetail = new CaseStudySolutionDetail();
            if (CSID.HasValue)
            {
                casedetail = _repo.GetCaseStudyById(CSID.Value);
            }
            var model = new CaseStudySolutionDetailVM
            {
                caseStudy = casedetail,
                caseStudySolutionlst = casestudyList
            };
            var assessment = _repo.GetAllAssessment();
            ViewBag.assessmentList = new SelectList(assessment, "AssessmentID", "AsssessmentName");
            var competency = _repo.GetAllcompetency();
            ViewBag.competencyList = new SelectList(competency, "CID", "CDescription");
            return View(model);
        }

        [HttpPost]
        [CustomAuthorize(UserRoles.PM,UserRoles.Admin)]
        public IActionResult CreateContent(CaseStudySolutionDetailVM caseStudySolutionDetail)
        {
            string msg = string.Empty;
            try
            {
                var casedetail = caseStudySolutionDetail.caseStudy;

                if (!ModelState.IsValid)
                {
                    caseStudySolutionDetail.caseStudySolutionlst = _repo.GetAllCaseStudy();
                }

                if (casedetail.CSID == 0)
                {
                    //Save

                    //if (ModelState.IsValid)
                    //{
                    casedetail.IsReviewed = false;
                    casedetail.CreatedBy = HttpContext.Session.GetString("UserId");
                    casedetail.CreatedOn = DateTime.Now;
                    msg = _bussiness.CreateContentBL(casedetail);
                    if (msg == "success")
                    {
                        TempData["Success"] = "Case study content created Successfully!!";
                    }
                    else
                    {
                        TempData["Success"] = "Error while creating content, Please try after some time!!";
                    }
                    return RedirectToAction("CreateContent");
                    //}
                }
                else
                {
                    //Update
                    casedetail.LastModifiedBy = HttpContext.Session.GetString("UserId");
                    casedetail.LastModifiedOn = DateTime.Now;
                    //casedetail.IsReviewed = true;
                    msg = _bussiness.UpdateCaseStudyBL(casedetail);
                    if (msg == "success")
                    {
                        TempData["Success"] = "Case study updated Successfully!!";
                    }
                    else
                    {
                        TempData["Success"] = "Error while updating case study, Please try after some time!!";
                    }

                }
                var assessment = _repo.GetAllAssessment();
                ViewBag.assessmentList = new SelectList(assessment, "AssessmentID", "AsssessmentName");

                var competency = _repo.GetAllcompetency();
                ViewBag.competencyList = new SelectList(competency, "CID", "CDescription");
                return RedirectToAction("CreateContent");
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                ViewBag.Error = "Error: Something went wrong!";
            }
            return View(caseStudySolutionDetail);
        }

        #endregion
    }
}
