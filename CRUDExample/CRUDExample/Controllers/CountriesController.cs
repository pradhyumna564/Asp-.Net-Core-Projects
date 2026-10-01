using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using ServiceContract;

namespace CRUDExample.Controllers
{
    [Route("controller")]
    public class CountriesController : Controller
    {
        private readonly ICountriesService _countriesService;

        public CountriesController(ICountriesService countriesService)
        {
            _countriesService = countriesService;
        }

        [Route("[action]")]
        public IActionResult UploadFromExcel()
        {
            return View();
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UploadFromExcel(IFormFile excelfile)
        {
            if(excelfile == null||excelfile.Length==0)
            {
                ViewBag.Message = "Please select a valid Excel file.";
                return View();
            }

            if(!Path.GetExtension(excelfile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Message = "Please select a valid Excel file with .xlsx extension.";
                return View();
            }

            int countriesCountInserted = await _countriesService.UploadCountriesFromExcel(excelfile);

            ViewBag.Message = $"{countriesCountInserted} Countries Uploaded";
            return View();
        }
    }
}
