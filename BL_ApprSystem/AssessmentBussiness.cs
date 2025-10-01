using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using DL_ApprSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_ApprSystem
{
    public class AssessmentBussiness
    {
        IAssessmentRepository _repo = new AssessmentRepository();
        #region Assessment
        public string CreateAssessmentBL(AssessmentDetail assessmentDetail)
        {
            string msg = string.Empty;
            try
            {
                msg = _repo.CreateAssessment(assessmentDetail);
                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }

        public string UpdateAssessmentBL(AssessmentDetail assessmentDetail)
        {
            string msg = string.Empty;
            try
            {
                msg = _repo.UpdateAssessment(assessmentDetail);
                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }


        public string CreateContentBL(CaseStudySolutionDetail caseStudy)
        {
            string msg = string.Empty;
            try
            {
                msg = _repo.CreateContentrepo(caseStudy);
                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }

        public string UpdateCaseStudyBL(CaseStudySolutionDetail caseStudy)
        {
            string msg = string.Empty;
            try
            {
                msg = _repo.UpdateCaseStudy(caseStudy);
                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }
        public IEnumerable<AssessmentDetail> GetAllAssessment()
        {
            return _repo.GetAllAssessment();
        }

        public IEnumerable<CompetencyMasterDetail> GetAllcompetency()
        {
            return _repo.GetAllcompetency();
        }

        public AssessmentDetail GetAssessmentByIdBL(int id) { 
        return _repo.GetAssessmentById(id);
        }

        #endregion
    }
}
