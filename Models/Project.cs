using System.ComponentModel.DataAnnotations;

namespace MindReadersprime.Models
{
    public class Project
    {
        [Key]
        public Int32 P_No { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        [Display(Name ="Name")]
        public String? P_Na { get; set; }

        [Required(ErrorMessage = "Location is Required")]
        [Display(Name = "Location")]
        public String? P_Loc { get; set; }

        [Required(ErrorMessage = "Type is Required")]
        [Display(Name = "Type")]
        public String? P_Typ { get; set; }

        [Required(ErrorMessage = "BuildUp Area is Required")]
        [Display(Name = "BuildUp Area")]
        public String? P_BAre { get; set; }

        [Required(ErrorMessage = "Plot Area is Required")]
        [Display(Name = "Plot Area")]
        public String? P_PAre { get; set; }

        [Required(ErrorMessage = "Total Units is Required")]
        [Display(Name = "Total Units")]
        public String? P_Unit { get; set; }

        [Required(ErrorMessage = "Facing is Required")]
        [Display(Name = "Facing")]
        public String? P_Fa { get; set; }

        [Required(ErrorMessage = "Launch Date is Required")]
        [Display(Name = "Launch Date")]
        public String? P_LDa { get; set; }

        [Required(ErrorMessage = "Investment Fulfill")]
        [Display(Name = "Investment Fulfill")]
        public String? P_IFu { get; set; }

        //[Required(ErrorMessage = "Image is Required")]
        [Display(Name = "Image")]
        public IFormFile? P_Im  { get; set; }
        public String? P_Img { get; set; }

        public Int32 P_RT { get; set; }
        public Int32 P_AT { get; set; }
        public Int32 P_CC { get; set; }
        public Int32 P_Id { get; set; }
    }
}
