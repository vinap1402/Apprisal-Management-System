using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model.ViewModel
{
    public class QuestionViewModel
    {
        public int QuestionId{ get; set; }
        public string Question { get; set; }
        public List<RadioOption> options { get; set; }
        public string SelectedOption { get; set; }
    }

    public class RadioOption {
        public string Text { get; set; }
        public int Value { get; set; }
    }
}
