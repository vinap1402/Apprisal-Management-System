using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class ErrorLog
    {
        [Key]
        public int Id { get; set; }

        public string? Message { get; set; }

        public string? StackTrace { get; set; }

        public string? Source { get; set; }

        public string? InnerException { get; set; }

        public DateTime LoggedOn { get; set; } = DateTime.Now;
    }
}
