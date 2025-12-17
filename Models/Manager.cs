using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class Manager
    {
        [Key]
        public Int32 M_No { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is Required")]
        public String? M_Na { get; set; }


        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email Id")]
        public String? M_Ema { get; set; }

        [Display(Name = "Mobile")]
        [Required(ErrorMessage = "Mobile is Required")]
        [DataType(DataType.PhoneNumber)]
        [MaxLength(10, ErrorMessage = "Mobile be longer than 10 characters.")]
        public String? M_Mob { get; set; }

        [Display(Name = "Address")]
        public String? M_Add { get; set; }

        public Int32 M_RT { get; set; }
        public Int32 M_AT { get; set; }
        public Int32 M_CC { get; set; }
        public Int32 M_Id { get; set; }

    }
}
