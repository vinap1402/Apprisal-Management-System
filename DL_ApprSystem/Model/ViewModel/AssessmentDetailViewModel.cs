using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model.ViewModel
{
    public class AssessmentDetailViewModel
    {
        public AssessmentDetail assessmentDetail { get; set; }
        public IEnumerable<AssessmentDetail> assessmentlist { get; set; }
    }
}
