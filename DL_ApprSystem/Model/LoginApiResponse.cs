using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class LoginApiResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string? userName { get; set; }
        public int? userRole { get; set; }
    }
}
