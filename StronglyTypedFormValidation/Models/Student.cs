using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace StronglyTypedFormValidation.Models
{
    public class Student
    {
        [DisplayName("Roll Number")]
        [Required(ErrorMessage ="Please Enter Roll Number")]
        public string Roll {  get; set; }
        [DisplayName("Student Number")]
        [Required(ErrorMessage = "Please Enter Student Name")]

        public string Name { get; set; }
        [DisplayName("Date of Birth")]
        public DateTime DOB { get; set; } = DateTime.Now;
        [DisplayName("Email Address")]
        [Required(ErrorMessage ="Please Enter Email Id")]
        [EmailAddress(ErrorMessage="Please Enter Correct Email Id")]
        public string Email {  get; set; }
        [DisplayName("Mobile Number")]
        [StringLength(12,MinimumLength =10,ErrorMessage ="Please enter mobile number between 10 to 12 digits")]
        public string Phone { get; set; }
    }
}
