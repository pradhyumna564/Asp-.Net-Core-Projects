using Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ServiceContract;
using Services;
using RepositaryContracts;
using Repositaries;
using Reppositary;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((HostBuilderContext context,IServiceProvider services,LoggerConfiguration loggerConfiguration) =>
{
    loggerConfiguration.ReadFrom.Configuration(context.Configuration).ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IPersonRepositary, PersonRepositary>();
builder.Services.AddScoped<ICountriesRepositary, CountriesRepositary>();

builder.Services.AddDbContext<ApplicationDbContext>(option=>{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath:"Rotativa");

ExcelPackage.License.SetNonCommercialPersonal("CRUDExample");
var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.MapControllers();
app.UseRouting();
app.UseStaticFiles();

app.Run();
