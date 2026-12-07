using Gym.Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Trainer
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invaild Format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is Required")]
        [RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Phone Number must be vaild ")]
        [DataType(DataType.PhoneNumber)]

        public string Phone { get; set; }
        [Required(ErrorMessage = "Building Number is Required")]
        [Display(Name = "Building NO .")]
        public int Buildingnumber { get; set; }

        [Required(ErrorMessage = "City is Required")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "City can only contain letters or space")]
        public string City { get; set; }

        [Required(ErrorMessage = "Street is Required")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Street can only contain letters or space")]
        public string Street { get; set; }

        [Required(ErrorMessage = "Speciality is Required")]
        [EnumDataType(typeof(Specialties), ErrorMessage = "Speciality is False")]

        public Specialties Speciality { get; set; }
    }
}
