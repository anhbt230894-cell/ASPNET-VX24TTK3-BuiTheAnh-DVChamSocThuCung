using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ChamSocThuCung.Models.ViewModels;

public sealed class NewPasswordAttribute : ValidationAttribute
{
    public NewPasswordAttribute() : base("Mật khẩu phải có ít nhất 8 ký tự, gồm chữ và số, tối đa 72 byte.") { }

    public override bool IsValid(object? value) =>
        value is null || value is string password && password.Length >= 8 &&
        password.Any(char.IsLetter) && password.Any(char.IsDigit) && Encoding.UTF8.GetByteCount(password) <= 72;
}

public class EmailVM
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(100, ErrorMessage = "Email dài tối đa 100 ký tự.")]
    public string Email { get; set; } = "";
}

public class ForgotPasswordVM : EmailVM
{
    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"0[0-9]{9}", ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
    public string Phone { get; set; } = "";
}

public class RegisterVM : ForgotPasswordVM
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, ErrorMessage = "Họ và tên dài tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Mật khẩu")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [NewPassword]
    public string Password { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu.")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginVM : EmailVM
{
    [Display(Name = "Mật khẩu")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class NewPasswordVM
{
    [Display(Name = "Mật khẩu mới")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [NewPassword]
    public string Password { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu mới")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu mới.")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    public string ConfirmPassword { get; set; } = "";
}

public class ResetPasswordVM : NewPasswordVM
{
    public string? Token { get; set; }
}

public class ChangePasswordVM : NewPasswordVM
{
    [Display(Name = "Mật khẩu hiện tại")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    public string OldPassword { get; set; } = "";
}

public class ProfileVM
{
    public string Email { get; set; } = "";

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, ErrorMessage = "Họ và tên dài tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"0[0-9]{9}", ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Địa chỉ")]
    [StringLength(250, ErrorMessage = "Địa chỉ dài tối đa 250 ký tự.")]
    public string? Address { get; set; }
}
