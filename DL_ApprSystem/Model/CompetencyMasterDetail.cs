using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class CompetencyMasterDetail
    {
        [Key]
        public int CID { get; set; }

        [Required]
        [DisplayName("Competency Description")]

        public string CDescription { get; set; }
        public string CreatedBy { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime? CreatedOn { get; set; }
    }
}
