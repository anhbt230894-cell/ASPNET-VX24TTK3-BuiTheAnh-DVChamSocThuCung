# ASPNET-VX24TTK3-BuiTheAnh-DVChamSocThuCung
# Patie · Đặt dịch vụ chăm sóc thú cưng tại nhà

Ứng dụng web quản lý yêu cầu chăm sóc thú cưng tại địa chỉ của khách hàng, được xây dựng bằng ASP.NET Core MVC trên .NET 10. Giao diện sử dụng tiếng Việt; khu vực quản trị có thanh điều hướng bên trái.

## 1. Tổng quan dự án

### Chức năng chính

| Đối tượng | Chức năng |
| --- | --- |
| Khách vãng lai | Xem, tìm kiếm và lọc dịch vụ; xem chi tiết; đăng ký, đăng nhập và yêu cầu đặt lại mật khẩu. |
| Khách hàng | Quản lý hồ sơ cá nhân và thú cưng; đổi mật khẩu; đặt lịch với một hoặc nhiều dịch vụ; theo dõi chi tiết và hủy lịch theo điều kiện. |
| Quản trị viên | Xem thống kê; xác nhận, phân công nhân viên và cập nhật tiến độ đơn; quản lý dịch vụ, ảnh dịch vụ, nhân viên và tài khoản khách hàng. |

Nhân viên là hồ sơ phục vụ phân công, chưa có khu vực đăng nhập riêng. Sau khi đăng nhập, quản trị viên được chuyển đến trang Thống kê.

### Quy tắc nghiệp vụ

- Một đơn gắn với một thú cưng thuộc khách hàng và ít nhất một dịch vụ đang hoạt động.
- Giờ bắt đầu từ 07:00 đến 20:00 theo giờ Việt Nam, cách thời điểm đặt ít nhất hai giờ. Thời điểm hẹn được lưu theo UTC.
- Đơn giá, tổng tiền và tổng thời lượng được xác định tại máy chủ khi lập đơn.
- Nhân viên được phân công phải đang hoạt động và không trùng lịch với đơn Đã xác nhận hoặc Đang thực hiện.
- Khách hàng chỉ được hủy đơn Chờ xác nhận hoặc Đã xác nhận, có lý do và còn ít nhất hai giờ trước giờ hẹn.
- Thanh toán bằng tiền mặt sau khi hoàn thành. Doanh thu thống kê là tổng giá trị đơn Hoàn thành theo ngày hẹn.
- Hồ sơ thú cưng sử dụng xóa mềm; dịch vụ, nhân viên và tài khoản được quản lý bằng trạng thái hoạt động.
- Thông báo kết quả tự đóng sau 2,2 giây; các thao tác cần xác nhận hiển thị hộp thoại riêng.

### Công nghệ

ASP.NET Core MVC, C#, Razor Views, Entity Framework Core, SQL Server, Bootstrap 5, CSS và JavaScript. Hệ thống xác thực bằng cookie, phân quyền theo vai trò và băm mật khẩu bằng BCrypt. Các phiên bản thư viện được khai báo trong tệp project.

## 2. Cấu trúc mã nguồn

Solution và project nằm cùng thư mục. Cấu trúc dưới đây tính từ thư mục chứa README:

```text
.
├── ChamSocThuCung.sln          # Solution
├── ChamSocThuCung.csproj       # Project và các gói phụ thuộc
├── Program.cs                 # Cấu hình ứng dụng, định tuyến và khởi tạo dữ liệu
├── appsettings.json           # Cấu hình chung và kết nối cơ sở dữ liệu
├── appsettings.Development.json
├── Areas/
│   └── Admin/                 # Controller và View của khu vực quản trị
├── Controllers/               # Tiếp nhận yêu cầu của trang công khai và khách hàng
├── Data/
│   ├── ChamSocThuCungDbContext.cs
│   ├── DbSeeder.cs            # Áp dụng migrations và khởi tạo quản trị viên
│   └── Migrations/            # Lịch sử thay đổi lược đồ và dữ liệu mẫu
├── Helpers/                   # Xử lý thời gian, mật khẩu và tải ảnh
├── Models/
│   ├── Entities/              # Các thực thể dữ liệu
│   └── ViewModels/            # Dữ liệu biểu mẫu và màn hình
├── Services/                  # Xử lý nghiệp vụ và truy vấn dữ liệu
├── Views/                     # Giao diện Razor và bố cục dùng chung
├── Properties/
│   └── launchSettings.json    # Hồ sơ khởi chạy
└── wwwroot/
    ├── css/
    ├── js/
    ├── lib/
    └── images/                # Ảnh giao diện và ảnh dịch vụ
```

`bin` và `obj` được sinh khi biên dịch, không cần đưa vào gói bàn giao mã nguồn.

## 3. Tải mã nguồn

### Tải bằng Git

Cài Git, mở PowerShell tại thư mục muốn lưu dự án, sau đó nhập địa chỉ clone lấy từ trang kho mã nguồn:

```powershell
$repositoryAddress = Read-Host "Nhập địa chỉ clone của kho mã nguồn"
git clone "$repositoryAddress"
```

### Tải tệp ZIP

Trên trang kho mã nguồn, chọn tải mã nguồn dạng ZIP và giải nén toàn bộ vào thư mục mong muốn. Nếu nhận gói mã nguồn bàn giao, giải nén gói đó theo cách tương tự.

Sau khi tải, mở thư mục chứa `ChamSocThuCung.sln` và `ChamSocThuCung.csproj`. **Các lệnh ở phần sau được thực hiện trong thư mục này**, không phụ thuộc ổ đĩa hoặc tên thư mục cha.

## 4. Chuẩn bị môi trường

- .NET 10 **SDK** để khôi phục thư viện, biên dịch và chạy ứng dụng.
- SQL Server đang hoạt động và tài khoản có quyền tạo hoặc cập nhật cơ sở dữ liệu.
- Kết nối Internet để tải các gói NuGet trong lần khôi phục đầu tiên.
- Trình duyệt web. Visual Studio hỗ trợ .NET 10 là lựa chọn bổ sung nếu chạy bằng giao diện IDE.

Kiểm tra SDK:

```powershell
dotnet --list-sdks
```

Danh sách phải có SDK thuộc dòng .NET 10.

## 5. Cấu hình và chạy dự án

### Bước 1: Cấu hình kết nối SQL Server

Ứng dụng đọc khóa `ConnectionStrings:ChamSocThuCungDb`. Có thể sửa cấu hình theo môi trường hoặc lưu giá trị riêng trên máy bằng User Secrets. Ví dụ sau sử dụng xác thực Windows, cho phép nhập tên máy chủ và tên cơ sở dữ liệu khi thực hiện:

```powershell
$sqlServerInstance = Read-Host "Nhập tên máy chủ hoặc phiên bản SQL Server trên máy"
$databaseName = Read-Host "Nhập tên cơ sở dữ liệu dành cho dự án"
$connectionString = "Server=$sqlServerInstance;Database=$databaseName;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:ChamSocThuCungDb" "$connectionString" --project .\ChamSocThuCung.csproj
```

Nhập đúng tên phiên bản SQL Server đã cài đặt hoặc tên LocalDB đang sử dụng. Nếu dùng xác thực SQL Server, cấu hình chuỗi kết nối phù hợp với tài khoản được cấp. User Secrets được ứng dụng đọc trong môi trường Development và không nằm trong gói mã nguồn.

### Bước 2: Thiết lập tài khoản quản trị đầu tiên

Cấu hình tài khoản theo thông tin của người nhận dự án:

```powershell
$initialAdminEmail = Read-Host "Nhập email quản trị"
$initialAdminPhone = Read-Host "Nhập số điện thoại quản trị"
$initialAdminPassword = Read-Host "Nhập mật khẩu quản trị" -AsSecureString
$initialAdminCredential = New-Object System.Management.Automation.PSCredential($initialAdminEmail, $initialAdminPassword)
@{
    "InitialAdmin:Email" = $initialAdminEmail
    "InitialAdmin:Phone" = $initialAdminPhone
    "InitialAdmin:Password" = $initialAdminCredential.GetNetworkCredential().Password
} | ConvertTo-Json | dotnet user-secrets set --project .\ChamSocThuCung.csproj
```

Mật khẩu phải có ít nhất tám ký tự, gồm chữ và số, tối đa 72 byte UTF-8. Số điện thoại sử dụng 10 chữ số và bắt đầu bằng 0.

Cấu hình này chỉ tạo tài khoản khi cơ sở dữ liệu **chưa có quản trị viên**, không đặt lại mật khẩu tài khoản đã tồn tại. Với dữ liệu được khôi phục từ bản sao lưu, sử dụng tài khoản tương ứng trong cơ sở dữ liệu đó. Mã nguồn có giá trị dự phòng cho môi trường phát triển; các bước trên thiết lập thông tin riêng cho lần khởi tạo mới.

### Bước 3: Khôi phục thư viện và biên dịch

```powershell
dotnet restore .\ChamSocThuCung.sln
dotnet build .\ChamSocThuCung.sln --no-restore
```

### Bước 4: Khởi chạy

```powershell
dotnet run --project .\ChamSocThuCung.csproj --launch-profile http
```

Hồ sơ `http` chạy trong môi trường Development. Mở địa chỉ được in ở dòng **`Now listening on:`** của terminal; địa chỉ và cổng lấy từ cấu hình khởi chạy hiện tại. Nếu trình duyệt không tự mở, sao chép chính địa chỉ đó để truy cập.

Từ trang chủ, chọn **Đăng nhập** hoặc **Đăng ký**. Đăng nhập bằng tài khoản quản trị để vào trang Thống kê. Nhấn `Ctrl+C` trong terminal để dừng ứng dụng.

Khi khởi động, ứng dụng tự áp dụng migrations, tạo cơ sở dữ liệu nếu chưa tồn tại và tài khoản kết nối có đủ quyền. Dữ liệu mẫu gồm vai trò, dịch vụ và nhân viên; quản trị viên được tạo theo cấu hình khởi tạo. Khách hàng có thể tạo tài khoản qua giao diện Đăng ký.

### Chạy bằng Visual Studio

Mở `ChamSocThuCung.sln` bằng Visual Studio hỗ trợ .NET 10 và khối lượng công việc **ASP.NET and web development**. Thực hiện cấu hình ở Bước 1–2, chọn project làm dự án khởi động, chọn hồ sơ `http` rồi nhấn `F5` hoặc `Ctrl+F5`. Địa chỉ truy cập lấy từ trình duyệt được mở hoặc thông tin khởi động trong cửa sổ Output.

## 6. Cơ sở dữ liệu và hình ảnh

- **Khởi tạo dữ liệu:** Migrations tạo lược đồ và dữ liệu mẫu khi ứng dụng khởi động. Với cơ sở dữ liệu mới, không cần nhập tệp SQL riêng nếu tài khoản kết nối có đủ quyền.
- **Dữ liệu phát sinh:** Tài khoản, hồ sơ thú cưng và đơn đặt lịch được lưu trong SQL Server, tách biệt với mã nguồn. Để sử dụng lại dữ liệu hiện có trong môi trường khác, cần sao lưu, khôi phục cơ sở dữ liệu và cập nhật cấu hình kết nối.
- **Lưu trữ hình ảnh:** Ảnh giao diện nằm trong `wwwroot/images`; ảnh dịch vụ tải lên nằm trong `wwwroot/images/services`. Khi sao lưu hoặc triển khai lại, cần giữ đầy đủ các tệp ảnh tương ứng với dữ liệu trong cơ sở dữ liệu.
- **Tải ảnh dịch vụ:** Biểu mẫu thêm và sửa dịch vụ hỗ trợ chọn tệp JPG, PNG hoặc WebP có dung lượng lớn hơn 0 và không quá 5 MB. Nếu không chọn ảnh mới khi chỉnh sửa, hệ thống giữ nguyên ảnh hiện tại.
- **Đường dẫn hình ảnh:** Ảnh được tham chiếu theo đường dẫn của ứng dụng. Việc thay đổi ổ đĩa hoặc thư mục lưu dự án không ảnh hưởng đến khả năng hiển thị khi cấu trúc thư mục và các tệp ảnh được giữ nguyên.
- **Cấu hình môi trường:** User Secrets và biến môi trường được thiết lập riêng cho từng môi trường chạy, không được lưu kèm trong thư mục mã nguồn.

## 7. Xử lý lỗi thường gặp

| Hiện tượng | Cách kiểm tra |
| --- | --- |
| Không nhận lệnh `dotnet` hoặc không hỗ trợ framework | Kiểm tra đã cài .NET 10 SDK và mở lại terminal sau khi cài. |
| Không kết nối được cơ sở dữ liệu | Kiểm tra SQL Server đang chạy, tên phiên bản, chuỗi kết nối và quyền của tài khoản. |
| Khởi tạo quản trị viên thất bại | Kiểm tra quy tắc mật khẩu, email và cấu hình `InitialAdmin`. Cấu hình khởi tạo không thay thế tài khoản đã tồn tại. |
| Cổng đang được sử dụng | Dừng phiên chạy cũ hoặc điều chỉnh cổng trong `Properties/launchSettings.json`, sau đó dùng địa chỉ khởi động mới. |
| Ảnh dịch vụ không hiển thị | Kiểm tra đã sao chép đủ ảnh trong `wwwroot/images` và dữ liệu ảnh tương ứng trong cơ sở dữ liệu. |

Luồng đặt lại mật khẩu khách hàng đối chiếu email và số điện thoại đã lưu; hệ thống chưa gửi mã qua email hoặc SMS. Chức năng cấp mật khẩu tạm hiển thị kết quả cho quản trị viên và chưa tự gửi đến khách hàng.

