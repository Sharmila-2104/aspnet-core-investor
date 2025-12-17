using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class Tenure
    {
        [Key]
        public Int32 T_No { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is Required")]
        public String? T_Na { get; set; }

        [Display(Name = "Term")]
        [Required(ErrorMessage = "Term is Required")]
        public Int32 T_Tem { get; set; }
        public Int32 T_RT { get; set; }
        public Int32 T_AT { get; set; }
        public Int32 T_CC { get; set; }
        public Int32 T_Id { get; set; }
    }
}
