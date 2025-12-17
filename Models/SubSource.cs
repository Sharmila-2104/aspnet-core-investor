using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class SubSource
    {
        [Key]
        public Int32 S_No { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is Required")]
        public String? S_Na { get; set; }
        public Int32 S_RT { get; set; }
        public Int32 S_AT { get; set; }
        public Int32 S_CC { get; set; }
        public Int32 S_Id { get; set; }
    }
}
