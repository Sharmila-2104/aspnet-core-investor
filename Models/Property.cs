using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class Property
    {
        public Int32 P_No { get; set; }
        public Int32 P_I_No { get; set; }

        [Display(Name = "Project")]
        public Int32 P_P_No { get; set; }

        [Display(Name = "Tenure")]
        public Int32 P_T_No { get; set; }

        [Display(Name = "Date of Investment")]
        public String? P_DaI { get; set; }

        [Display(Name = "Amount of Investment")]
        public Double P_AmI { get; set; }

        [Display(Name = "Intrest Rate")]
        public Double P_Ins { get; set; }

        [Display(Name = "Amount")]
        public Double P_Amo { get; set; }

        [Display(Name = "TDS")]
        public Int32 P_Tds { get; set; }

        [Display(Name = "Total")]
        public Double P_Tot { get; set; }
       
       
        public Int32 P_RT { get; set; }
       
        public Int32 P_AT { get; set; }
       
        public Int32 P_CC { get; set; }
       
        public Int32 P_Id { get; set; }
       
    }
}
