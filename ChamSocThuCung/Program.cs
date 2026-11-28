using System.Globalization;
using System.Threading.RateLimiting;
using ChamSocThuCung.Data;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((_, field) => $"{field} không hợp lệ.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Dữ liệu đã nhập không hợp lệ.");
    messages.SetValueIsInvalidAccessor(_ => "Giá trị đã nhập không hợp lệ.");
    messages.SetValueMustBeANumberAccessor(field => $"{field} phải là số.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Giá trị đã nhập phải là số.");
    messages.SetValueMustNotBeNullAccessor(field => $"Vui lòng nhập {field}.");
    messages.SetUnknownValueIsInvalidAccessor(field => $"{field} không hợp lệ.");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Dữ liệu đã nhập không hợp lệ.");
});
builder.Services.AddDbContext<ChamSocThuCungDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ChamSocThuCungDb")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "ChamSocThuCung.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
    options.Events.OnValidatePrincipal = async context =>
    {
        var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
        var current = await auth.ValidateSessionAsync(context.Principal!);
        if (current is null)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
            return;
        }
        context.ReplacePrincipal(current);
    };
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("TaiKhoan", context => RateLimitPartition.GetFixedWindowLimiter(
        (context.Connection.RemoteIpAddress, context.GetEndpoint()?.DisplayName),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("vi-VN")
    .AddSupportedCultures("vi-VN").AddSupportedUICultures("vi-VN"));
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("areas", "{area:exists}/{controller=Statistics}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

await using (var scope = app.Services.CreateAsyncScope())
{
    await DbSeeder.InitializeAsync(scope.ServiceProvider.GetRequiredService<ChamSocThuCungDbContext>(),
        app.Configuration, app.Environment.IsDevelopment());
}

await app.RunAsync();



