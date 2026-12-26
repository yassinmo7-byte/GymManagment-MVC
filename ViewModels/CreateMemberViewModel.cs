using MVC_GYM_WEB.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC_GYM_WEB.ViewModels
{
    public class CreateMemberViewModel
    {
        [Display(Name = "Full name")]
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Max is 50 min is 2")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must be letters or space only")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, ErrorMessage = "Email at max 100 chars")]
        [EmailAddress(ErrorMessage = " Email is InValid ")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date Of birth is required")]
        [Display(Name = "Date Of Birth")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; } = default!;

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; } = default!;

        [Required(ErrorMessage = "BuildingNumber is required")]
        [Range(1, 9000, ErrorMessage = "The valid range is from 1 to 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; } = default!;

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Max is 100 min is 2")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street must be letters or space only")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is Required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "City is 200 min is 2")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must be letters or space only")]
        public string City { get; set; } = default!;
    }
}