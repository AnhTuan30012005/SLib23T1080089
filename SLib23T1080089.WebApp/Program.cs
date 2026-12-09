using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.FileProviders;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.DataLayer.SQLServer;
using SLib23T1080089.WebApp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Cấu hình xác thực bằng Cookie (Cookie Authentication cho WebSecurityModels)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SLib.AuthCookie";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var userData = context.Principal?.GetUserData();
                if (userData == null || !int.TryParse(userData.UserId, out int empId))
                    return;

                var empService = context.HttpContext.RequestServices.GetRequiredService<IEmployeeService>();
                try
                {
                    var employee = await empService.GetEmployeeByIdAsync(empId);
                    if (!employee.IsWorking)
                    {
                        context.RejectPrincipal();
                        return;
                    }

                    if (!string.Equals(userData.DisplayName, employee.FullName, StringComparison.Ordinal) ||
                        !string.Equals(userData.Email, employee.Email, StringComparison.Ordinal))
                    {
                        userData.DisplayName = employee.FullName;
                        userData.UserName = employee.Email;
                        userData.Email = employee.Email;
                        context.ReplacePrincipal(userData.CreatePrincipal());
                        context.ShouldRenew = true;
                    }
                }
                catch
                {
                    context.RejectPrincipal();
                }
            }
        };
    });

#region Cấu hình Kết nối CSDL và Khởi tạo DbHelper

// 1. Đọc chuỗi kết nối từ appsettings.json
string connectionString = builder.Configuration.GetConnectionString("LibraryDB")
    ?? "Server=localhost;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

// 2. Gán chuỗi kết nối toàn cục cho DbHelper (dùng cho các DAL tĩnh/cơ bản)
DbHelper.ConnectionString = connectionString;

#endregion

#region Đăng ký Dependency Injection (DI)

// 1. Đăng ký các Repository của tầng DataLayer (vòng đời Scoped cho mỗi HTTP request)
// Author
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IAuthorsRepository, AuthorRepository>();
builder.Services.AddScoped<IAuthorDAL, AuthorRepository>();

// Category
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoriesRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryDAL, CategoryRepository>();

// Language
builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<ILanguagesRepository, LanguageRepository>();
builder.Services.AddScoped<ILanguageDAL, LanguageRepository>();

// Location
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationsRepository, LocationRepository>();
builder.Services.AddScoped<ILocationDAL, LocationRepository>();

// MemberType
builder.Services.AddScoped<IMemberTypeRepository, MemberTypeRepository>();
builder.Services.AddScoped<IMemberTypesRepository, MemberTypeRepository>();
builder.Services.AddScoped<IMemberTypeDAL, MemberTypeRepository>();

// Publisher
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
builder.Services.AddScoped<IPublishersRepository, PublisherRepository>();
builder.Services.AddScoped<IPublisherDAL, PublisherRepository>();

// 2. Đăng ký các Services của tầng BusinessLayer
// AuthorService
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<AuthorsService>();

// CategoryService
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<CategoriesService>();

// LanguageService
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<LanguagesService>();

// LocationService
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<LocationsService>();

// MemberTypeService
builder.Services.AddScoped<IMemberTypeService, MemberTypeService>();
builder.Services.AddScoped<MemberTypeService>();
builder.Services.AddScoped<MemberTypesService>();

// PublisherService
builder.Services.AddScoped<IPublisherService, PublisherService>();
builder.Services.AddScoped<PublisherService>();
builder.Services.AddScoped<PublishersService>();

// 3. Đăng ký Repositories & Services nhóm Nghiệp vụ (Book, BookCopy, Member, Employee, Loan)
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookCopyRepository, BookCopyRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILoanService, LoanService>();

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Phục vụ file ảnh bìa upload từ thư mục nằm bên ngoài WebApp/wwwroot
var externalUploadRoot = UploadStorageHelper.ResolveUploadRoot(builder.Configuration, builder.Environment.ContentRootPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(externalUploadRoot),
    RequestPath = UploadStorageHelper.RequestPathPrefix
});

#region Cấu hình văn hóa mặc định Việt Nam (vi-VN: ngày/tháng/năm, phân cách số)
var defaultCulture = new CultureInfo("vi-VN");
defaultCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
defaultCulture.DateTimeFormat.DateSeparator = "/";

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = [defaultCulture],
    SupportedUICultures = [defaultCulture]
};

app.UseRequestLocalization(localizationOptions);

CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;
#endregion

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
