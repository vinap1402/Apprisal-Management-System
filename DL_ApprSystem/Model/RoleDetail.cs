using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class RoleDetail
    {
        [Key]
        public int RoleID { get; set; }

        [Required(ErrorMessage ="Role Name is required")]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string RoleName { get; set; }

        [Required(ErrorMessage ="Description is required")]
        public String Description { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual ICollection<UserDetail> UserDetails { get; set; }
    }
}
