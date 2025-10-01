using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class AssessmentDetail
    {
        [Key]
        public int AssessmentID { get; set; }

        [Required]
        [Display(Name = "Asssessment Name")]
        public string AsssessmentName { get; set; }

        [Required(ErrorMessage = "Please select Assessment Date")]
        [Display(Name = "Assessment Date")]
        public DateTime AssmtDate { get; set; }

        [Display(Name = "Description")]
        [Required]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Active")]
        public Boolean IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}
