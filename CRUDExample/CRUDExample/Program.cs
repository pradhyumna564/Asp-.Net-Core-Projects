using Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ServiceContract;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();

builder.Services.AddDbContext<PersonsDbContext>(option=>{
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
