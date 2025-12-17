using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace MindReadersPrime.Models
{
    public class Login
    {
        public Int32 L_No { get; set; }
        public String? L_Name { get; set; }
        public String? L_Email { get; set; }

        [Required(ErrorMessage = "Your Username is Required")]
        [MaxLength(16, ErrorMessage = "Username cannot be longer than 16 characters.")]
        public String? L_Log { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Your Password is Required")]
        [MaxLength(32, ErrorMessage = "Password be longer than 32 characters.")]
        public String? L_Pas { get; set; }

        public bool L_Ri1 { get; set; }
        public bool L_Ri2 { get; set; }
        public bool L_Ri3 { get; set; }
        public bool L_Ri4 { get; set; }
        public bool L_Ri5 { get; set; }
        public bool L_Ri6 { get; set; }
        public bool L_Ri7 { get; set; }
        public bool L_Ri8 { get; set; }
        public bool L_Ri9 { get; set; }
        public Int32 L_Uc { get; set; }

        public Int32 L_Id { get; set; }
    }
}