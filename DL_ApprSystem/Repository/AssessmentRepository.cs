using ApprSystem_Utility;
using DL_ApprSystem.Abstract;
using DL_ApprSystem.DB_Utility;
using DL_ApprSystem.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Repository
{
    public class AssessmentRepository :IAssessmentRepository
    {
        ContextApprSystem _context = new ContextApprSystem();

        #region Assessment
        public string CreateAssessment(AssessmentDetail assessment)
        {
            string msg = string.Empty;
            try
            {
                _context.assessmentDetails.Add(assessment);
                _context.SaveChanges();

                msg = "success";
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                msg = "Failed: " + ex.Message;
            }
            return msg;
        }

        public string UpdateAssessment(AssessmentDetail assessment)
        {
            string msg = string.Empty;
            try
            {
                var oldassessment=_context.assessmentDetails.FirstOrDefault(x=>x.AssessmentID==assessment.AssessmentID);
                if (oldassessment != null)
                {
                    oldassessment.AsssessmentName = assessment.AsssessmentName;
                    oldassessment.AssmtDate = assessment.AssmtDate;
                    oldassessment.Description = assessment.Description;
                    oldassessment.IsActive = assessment.IsActive;
                    _context.SaveChanges();
                    msg = "success";
                }
                else {
                    msg = "Assessment not found";
                }

            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                msg = "Failed: " + ex.Message;
            }
            return msg;
        }

        public string UpdateCaseStudy(CaseStudySolutionDetail casestudy)
        {
            string msg = string.Empty;
            try
            {
                var oldcasestudy = _context.caseStudySolutionDetails.FirstOrDefault(x => x.CSID == casestudy.CSID);
                if (oldcasestudy != null)
                {
                    oldcasestudy.CaseStudy = casestudy.CaseStudy;
                    oldcasestudy.AssessmentID = casestudy.AssessmentID;
                    oldcasestudy.Soln1 = casestudy.Soln1;
                    oldcasestudy.Comp1 = casestudy.Comp1;
                    oldcasestudy.Soln2 = casestudy.Soln2;
                    oldcasestudy.Comp2 = casestudy.Comp2;
                    oldcasestudy.Soln3 = casestudy.Soln3;
                    oldcasestudy.Comp3 = casestudy.Comp3;
                    oldcasestudy.Soln4 = casestudy.Soln4;
                    oldcasestudy.Comp4 = casestudy.Comp4;
                    oldcasestudy.IsReviewed = casestudy.IsReviewed;
                    _context.SaveChanges();
                    msg = "success";
                }
                else
                {
                    msg = "Case study not found";
                }

            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                msg = "Failed: " + ex.Message;
            }
            return msg;
        }

        public string CreateContentrepo(CaseStudySolutionDetail caseStudy)
        {
            string msg = string.Empty;
            try
            {
                _context.caseStudySolutionDetails.Add(caseStudy);
                _context.SaveChanges();

                msg = "success";
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                msg = "Failed: " + ex.Message;
            }
            return msg;
        }

        public IEnumerable<AssessmentDetail> GetAllAssessment()
        {
            return _context.assessmentDetails.ToList().Distinct().ToList();
        }

        public IEnumerable<CompetencyMasterDetail> GetAllcompetency()
        {
            return _context.competencyMasterDetails.ToList();
        }

        public AssessmentDetail GetAssessmentById(int id)
        {
            try
            {
                return _context.assessmentDetails.FirstOrDefault(c => c.AssessmentID == id);
            }
            catch (Exception ex)
            {

                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                return null;
            }
        }

        public CaseStudySolutionDetail GetCaseStudyById(int id)
        {
            try
            {
                return _context.caseStudySolutionDetails.FirstOrDefault(c => c.CSID == id);
            }
            catch (Exception ex)
            {

                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                return null;
            }
        }

        public IEnumerable<CaseStudySolutionDetail> GetAllCaseStudy()
        {
            return _context.caseStudySolutionDetails.ToList().ToList();
        }

        #endregion
    }
}
