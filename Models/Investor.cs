using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class Investor
    {
        [Key] 
        public Int32 I_No {  get; set; }

        [Display(Name ="Name")]
        [Required(ErrorMessage ="Name is Required")]
        public String? I_Na { get; set; }

        [Display(Name ="Code")]
        [Required(ErrorMessage = "Code is Required")]
        public String? I_Co { get; set; }

        [Display(Name ="Mobile Number")]
        [Required(ErrorMessage = "Mobile Number is Required")]
        public String? I_Mob { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email is Required")]
        public String? I_Ema { get; set; }

        [Display(Name = "Aadhar Number")]
        [Required(ErrorMessage = "Aadhar Number is Required")]
        public Int32 I_Adh { get; set; }

        [Display(Name = "Pan Number")]
        [Required(ErrorMessage = "Pan Number is Required")]
        public String? I_Pan { get; set; }

        [Display(Name = "Occupation")]
        [Required(ErrorMessage = "Occupation is Required")]
        public String? I_Occ { get; set; }

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Company Name is Required")]
        public String? I_CNa { get; set; }

        [Display(Name = "Salary")]
        [Required(ErrorMessage = "Salary is Required")]
        public String? I_Sal { get; set; }

        [Display(Name = "Enroll Date")]
        [Required(ErrorMessage = "Enroll Date is Required")]
        public String? I_Enr { get; set; }

        [Display(Name = "Source")]
        [Required(ErrorMessage = "Source is Required")]
        public Int32 I_S_No { get; set; }

        [Display(Name = "Manager")]
        [Required(ErrorMessage = "Manager is Required")]
        public Int32 I_M_No { get; set; }

        [Display(Name = "UserName")]        
        
        public String? I_User { get; set; }
        [Display(Name = "Password")]
        public String? I_Pass { get; set; }
        
        public Int32 I_RT { get; set; }
        public Int32 I_AT { get; set; }
        public Int32 I_CC { get; set; }
        public Int32 I_Id { get; set; }
    }
}
