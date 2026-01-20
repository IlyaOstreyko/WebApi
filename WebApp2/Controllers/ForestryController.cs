using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Mvc;
using WebApp2.Interfaces;
using WebApp2.Models;
using WebApp2.Models_leshoz;
using WebApp2.ModelsForJSON;
using WebApp2.Repository;

namespace WebApp2.Controllers
{
    [ApiController]
    [Route("forestry_list")]
    public class ForestryController : Controller
    {
        IForestryRepository<Forestry> dbForestryList;
        public ForestryController()
        {
            dbForestryList = new ForestryRepository();
        }
        [HttpGet(template: "get_forestry_list_json", Name = "get_forestry_list_json")]
        public IActionResult GetForestryListJSON()
        {
            List<Forestry> forestryList = dbForestryList.GetAllForestryList();

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,  // Включаем красивое форматирование
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull  // Игнорируем null значения
            };
            var jsonOptions = new Microsoft.AspNetCore.Http.Json.JsonOptions();

            var forestryListJSON = JsonSerializer.Serialize(forestryList, options);
            byte[] bytes = Encoding.UTF8.GetBytes(forestryListJSON);
            var memoryStream = new MemoryStream(bytes);
            memoryStream.Position = 0;
            return File(memoryStream, "application/forestry_json", "forestry_json_file.json");
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
