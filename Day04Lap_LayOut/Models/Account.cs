using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace Day04Lap_LayOut.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }
        [
            Display(Name ="Ho va ten"),
            Required(ErrorMessage ="Ho khong duoc de trong"),
            MinLength(6,ErrorMessage ="ho ten it nhat la 6 ki tu"),
            MaxLength(20,ErrorMessage ="Ho ten toi da 20 ki tu")
        ]
        public string FullName { get; set; }
        [
            Display(Name ="Email"),
            Required(ErrorMessage ="Email khong duoc de trong"),
            EmailAddress(ErrorMessage ="Email khong dung dinh dang")
            
        ]
        public string Email { get; set; }

        [Display(Name ="so dien thoai")]
        [DataType(DataType.PhoneNumber)]
        [Remote(action:"VerifyPhone",controller: "Account")]
        [Required(ErrorMessage ="so dien thoai khong duoc de trong")]
        public string Phone { get; set; }
        [
            Display(Name ="Dia chi thuong tru"),
            Required(ErrorMessage ="dia chi khong duoc de trong"),
            StringLength(35,ErrorMessage ="dia chi khong vuot qua 35 ki tu"),
        ]
        public string Address { get; set; }
        [Display(Name ="anh dai dien")]
        public string Avatar { get; set; }
        [
            Display(Name ="Ngay sinh"),
            Required(ErrorMessage ="Ngay sinh khong duoc de trong"),
            DataType(DataType.Date)
        ]
        public string Birthday { get; set; }
        [Display(Name =" Gioi tinh")]
        public string Gender { get; set; }
        [Display(Name ="Mat khau")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name ="Link Facebook ca nhan")]
        [Required(ErrorMessage ="Link Facebook khong duoc de trong")]
        [Url(ErrorMessage ="Url phai dung dinh dang bao gom http hoac https, ten mien vd: https://facebook.com/itvnsoft")]
        public string Facebook { get; set; }
    }
}
