using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model.ViewModel
{
    public class CaseStudySolutionDetailVM
    {
        public CaseStudySolutionDetail caseStudy { get; set; }
        public IEnumerable<CaseStudySolutionDetail> caseStudySolutionlst { get; set; }
    }
}
