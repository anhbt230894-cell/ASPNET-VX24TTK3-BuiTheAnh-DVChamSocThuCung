using System.ComponentModel.DataAnnotations;

using ChamSocThuCung.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ChamSocThuCung.Models.ViewModels;

public static class CatalogOptions
{
    public static IReadOnlyList<string> Categories { get; } = ["Tắm", "Cắt tỉa", "Y tế", "Trông giữ"];
    public static IReadOnlyList<string> PetTypes { get; } = ["Chó", "Mèo", "Khác"];
}

public record ServiceItem(int Id, string Name, string Category, string? Description, decimal Price, int Duration, string? Image, bool Active)
{
    public string ImageUrl
    {
        get
        {
            var path = Image ?? "/images/service-1.png";
            return path.StartsWith("/images/", StringComparison.Ordinal) ? "~" + path : path;
        }
    }
}

public record CatalogVM(PagedList<ServiceItem> Services, string? Search, string? Category);
public record StaffItem(int Id, string Name, string Phone, bool Active);
public record CustomerItem(int Id, string Name, string Email, string Phone, bool Active);
public record PetItem(int Id, string Name, string Type, string? Breed, int? Age, decimal? Weight, string? Notes);

public class ServiceEditVM
{
    [Display(Name = "Tên dịch vụ")]
    [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ.")]
    [StringLength(100, ErrorMessage = "Tên dịch vụ dài tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Loại dịch vụ")]
    [Required(ErrorMessage = "Vui lòng chọn loại dịch vụ.")]
    public string Category { get; set; } = "";

    [Display(Name = "Mô tả")]
    [StringLength(2000, ErrorMessage = "Mô tả dài tối đa 2.000 ký tự.")]
    public string? Description { get; set; }

    [Display(Name = "Giá (₫)")]
    [Required(ErrorMessage = "Vui lòng nhập giá.")]
    [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Giá phải từ 0 đến 999.999.999.999 đồng.")]
    [ModelBinder(BinderType = typeof(DecimalInputBinder))]
    public decimal? Price { get; set; }

    [Display(Name = "Thời lượng (phút)")]
    [Required(ErrorMessage = "Vui lòng nhập thời lượng.")]
    [Range(1, int.MaxValue, ErrorMessage = "Thời lượng phải lớn hơn 0 phút.")]
    public int? Duration { get; set; }

    [BindNever]
    public string? Image { get; set; }

    [Display(Name = "Ảnh dịch vụ")]
    public IFormFile? ImageFile { get; set; }
}

public class StaffEditVM
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, ErrorMessage = "Họ và tên dài tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"0[0-9]{9}", ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
    public string Phone { get; set; } = "";
}

public class PetEditVM
{
    [Display(Name = "Tên thú cưng")]
    [Required(ErrorMessage = "Vui lòng nhập tên thú cưng.")]
    [StringLength(50, ErrorMessage = "Tên thú cưng dài tối đa 50 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Loài")]
    [Required(ErrorMessage = "Vui lòng chọn loài.")]
    public string Type { get; set; } = "";

    [Display(Name = "Giống")]
    [StringLength(50, ErrorMessage = "Tên giống dài tối đa 50 ký tự.")]
    public string? Breed { get; set; }

    [Display(Name = "Tuổi (năm)")]
    [Range(0, int.MaxValue, ErrorMessage = "Tuổi phải từ 0 trở lên.")]
    public int? Age { get; set; }

    [Display(Name = "Cân nặng (kg)")]
    [Range(typeof(decimal), "0.01", "999.99", ErrorMessage = "Cân nặng phải từ 0,01 đến 999,99 kg.", ParseLimitsInInvariantCulture = true)]
    [ModelBinder(BinderType = typeof(DecimalInputBinder))]
    public decimal? Weight { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(300, ErrorMessage = "Ghi chú dài tối đa 300 ký tự.")]
    public string? Notes { get; set; }

    public string? ReturnUrl { get; set; }
}

