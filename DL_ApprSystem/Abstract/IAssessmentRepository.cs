using DL_ApprSystem.Model;
using DL_ApprSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Abstract
{
    public interface IAssessmentRepository 
    {
        string CreateAssessment(AssessmentDetail assessment);
        string UpdateAssessment(AssessmentDetail assessment);
        IEnumerable<AssessmentDetail> GetAllAssessment();
        IEnumerable<CompetencyMasterDetail> GetAllcompetency();
        string CreateContentrepo(CaseStudySolutionDetail caseStudy);
        AssessmentDetail GetAssessmentById(int id);
        string UpdateCaseStudy(CaseStudySolutionDetail casestudy);
        CaseStudySolutionDetail GetCaseStudyById(int id);
        IEnumerable<CaseStudySolutionDetail> GetAllCaseStudy();
    }
}
