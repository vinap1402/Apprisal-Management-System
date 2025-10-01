using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    public class UserDetail
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Column(TypeName ="varchar(50)")]
        public string UserID { get; set; }

        [Required]
        [PasswordPropertyText]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [MaxLength(50,ErrorMessage ="Name should not be greater than 50 characters.")]
        [Column(TypeName ="varchar(100)")]
        public string Name { get; set; }

        [Required]
        [Column(TypeName ="varchar(50)")]
        public String EmpID { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        [Column(TypeName ="varchar(50)")]
        public string Email { get; set; }

        [Required]
        public int RoleID { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [Required]
        public bool IsActive { get; set; }
        public DateTime? PasswordChangeDate { get; set; }

        [ForeignKey("RoleID")]
        public virtual RoleDetail? RoleDetail { get; set; }
    }
}
