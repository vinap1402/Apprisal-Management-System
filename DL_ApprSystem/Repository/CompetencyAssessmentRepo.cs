using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Repository
{
    public class CompetencyAssessmentRepo : ICompetencyAssessmentRepo
    {
        //CompetencyAssessmentRepo() { }  

        ContextApprSystem _context = new ContextApprSystem();

        public IEnumerable<CaseStudySolutionDetail> GetCaseStudyByAssessmentID()
        {
            return _context.caseStudySolutionDetails;
        }

    }
}
