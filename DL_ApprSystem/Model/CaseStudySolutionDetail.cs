using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class CaseStudySolutionDetail
    {
        [Key]
        public int CSID { get; set; }

        [Required]
        [Display(Name = "Type Case Study")]
        public string CaseStudy { get; set; }

        [Required]
        [ForeignKey("AssessmentID")]
        [Display(Name = "Assessment")]
        public int AssessmentID { get; set; }

        [Required]
        [Display(Name = "Solution - 1")]
        public string Soln1 { get; set; }
        [Required]
        public int Comp1 { get; set; }
        [Required]
        [Display(Name = "Solution - 2")]
        public string Soln2 { get; set; }
        [Required]
        public int Comp2 { get; set; }
        [Required]
        [Display(Name = "Solution - 3")]
        public string Soln3 { get; set; }
        [Required]
        public int Comp3 { get; set; }
        [Required]
        [Display(Name = "Solution - 4")]
        public string Soln4 { get; set; }
        [Required]
        public int Comp4 { get; set; }

        [Required]
        public Boolean IsReviewed { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }

    }
}
