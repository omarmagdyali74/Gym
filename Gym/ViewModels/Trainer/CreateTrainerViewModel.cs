using Gym.Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Trainer
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 And 50")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Name can only contain letters or space")]
        public string Name { get; set; } = default;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invaild Format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is Required")]
        [RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Phone Number must be vaild ")]
        [DataType(DataType.PhoneNumber)]

        public string Phone { get; set; }
        [Required(ErrorMessage = "Date Of Birth is Required")]
        [DataType(DataType.Date)]
        public DateOnly Dob { get; set; }
        [Required(ErrorMessage = "Gender is Required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is Required")]

        public Gender Gender { get; set; }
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
        [EnumDataType(typeof(Specialties),ErrorMessage = "Speciality is False")]

        public string Speciality { get; set; }
    }
}

    

