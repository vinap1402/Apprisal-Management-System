using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    [Table("CompetencyAssessmentDetail")]
    public class CompetencyAssessmentDetail
    {
        [Key]
        public int ResponseID { get; set; }
        [Required]
        [ForeignKey("AssessmentID")]
        public int AssessmentID { get; set; }
        [Required]
        [ForeignKey("CSID")]
        public int CSID { get; set; }
        [Required]
        public int SolutionID { get; set; }
        [Required]
        [ForeignKey("UserID")]
        public string UserID { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
