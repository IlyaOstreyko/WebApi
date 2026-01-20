using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using AutoMapper;
using Humanizer;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;
using Newtonsoft.Json.Linq;
using NuGet.Protocol;
using WebApp2.Interfaces;
using WebApp2.Mappers;
using WebApp2.Models;
using WebApp2.Models_leshoz;
using WebApp2.ModelsForJSON;
using WebApp2.Repository;

namespace WebApp2.Controllers
{
    [ApiController]
    [Route("final_json")]
    public class FinalJSONController : ControllerBase
    {
        ISubcompartmentRepository<Subcompartment> dbSubcompartment;
        ICompartmentRepository<Compartment> dbCompartment;
        IForestryRepository<Forestry> dbForestryList;
        //private readonly IMapper _mapper;

        //private static readonly List<Subcompartment> Subcompartments = new List<Subcompartment>();

        public FinalJSONController()
        {
            dbSubcompartment = new SubcompartmentRepository();
            dbCompartment = new CompartmentRepository();
            dbForestryList = new ForestryRepository();
            //_mapper = new Mappers.AutoMapper();
        }
        //[HttpGet(Name = "GetSubcompartments")]
        //public IEnumerable<Subcompartment> Get()
        //{
        //    // return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    // {
        //    //     Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //    //     TemperatureC = Random.Shared.Next(-20, 55),
        //    //     //Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //    // })
        //    //.ToArray();
        //    var allSubcompartment = db.GetAllSubcompartments();
        //    return allSubcompartment;
        //}
        [HttpGet(template: "get_json/{Code}", Name = "get_json/{Code}")]
        public IActionResult GetJSON(long Code)
        {
            
            Forestry forestry = dbForestryList.GetForestry(Code);
            string nameDbForestry = forestry.DbName;
            if (nameDbForestry != null)
            {
                ILeshozRepository dbLeshozWithNameDB = new LeshozRepository(nameDbForestry);
                ISubcompartmentCharacteristicsRepository<SubcompartmentCharacteristics> dbSubcompartmentCharacteristicsWithNameDB = new SubcompartmentCharacteristicsRepository(nameDbForestry);
                ISubcompartmentRepository<Subcompartment> dbSubcompartmentWithNameDB = new SubcompartmentRepository(nameDbForestry);
                ICompartmentRepository<Compartment> dbCompartmentWithNameDB = new CompartmentRepository(nameDbForestry);
                
               
                LeshozForJSON modelForFinalJSON = dbLeshozWithNameDB.GetLeshozData();

                ///раскомитить начало

                List<SubcompartmentCharacteristicsForJSON> subcompartmentCharForJSON = dbSubcompartmentCharacteristicsWithNameDB.GetAllSubcompartmentCharacteristicsForJSON();
                List<SubcompartmentForJSON> subcompartmentsForJSON = dbSubcompartmentWithNameDB.GetAllSubcompartmentsForJSON();

                ///раскомитить конец

                // переменная для проверки есть ли в каком либо выделе более одного SubcompartmentCharacteristics
                //int numberOfRepetitions = 0;


                ///раскомитить начало

                foreach (SubcompartmentForJSON subcompartment in subcompartmentsForJSON)
                {
                    //var subcompartmentCharTest = subcompartmentCharForJSON.Where(u => u.Compartment == subcompartment.NumKv && u.Subcompartment == subcompartment.NumVd);
                    //if (subcompartmentCharTest != null && subcompartmentCharTest.Count() > 1)
                    //{
                    //numberOfRepetitions++;
                    //}
                    var subcompartmentChar = subcompartmentCharForJSON.FirstOrDefault(u => u.Id == subcompartment.Forestcode);
                    subcompartment.SubcompartmentCharacteristicsForJSON = subcompartmentChar;
                }

                List<CompartmentForJSON> compartmentsForJSON = dbCompartmentWithNameDB.GetAllCompartmentsForJSON();

                foreach (CompartmentForJSON compartments in compartmentsForJSON)
                {
                    var subcompartment = subcompartmentsForJSON.Where(u => u.NumKv == compartments.NumKv && u.NumLch == compartments.NumLch).ToList();
                    compartments.SubcompartmentsForJSON = subcompartment;
                }

                ///раскомитить конец


                //код для подсчета
                //long numGeomCompart = 0;
                //long numGeomSubompart = 0;

                //foreach (CompartmentForJSON compartments in compartmentsForJSON)
                //{
                //    numGeomCompart += compartments.Geom.Count();
                //    foreach (SubcompartmentForJSON subcompartments in compartments.SubcompartmentsForJSON)
                //    {
                //        numGeomSubompart += subcompartments.Geom.Count();

                //    }
                //}

                ///старый вариант начало 

                ////modelForFinalJSON.SubcompartmentsForJSON = subcompartmentsForJSON;
                //modelForFinalJSON.VersionBD = forestry.Version;
                ////modelForFinalJSON.DateUpdate = forestry.
                //modelForFinalJSON.CompartmentsForJSON = compartmentsForJSON;

                //var options = new JsonSerializerOptions
                //{
                //    WriteIndented = true,  // Включаем красивое форматирование
                //                           //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull  // Игнорируем null значения
                //};
                //var jsonOptions = new Microsoft.AspNetCore.Http.Json.JsonOptions();

                //var finalJSON = JsonSerializer.Serialize(modelForFinalJSON, options);
                ////var jObject = JObject.Parse(finalJSON);
                ////jObject["$type"] = "compartments"; // Переименовываем тип
                ////return Content(jObject.ToString(), "application/json");
                //byte[] bytes = Encoding.UTF8.GetBytes(finalJSON);
                //var memoryStream = new MemoryStream(bytes);
                //memoryStream.Position = 0;
                //return File(memoryStream, "application/json", "TestJSONFile.json");

                ///старый вариант конец
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true, // МАКСИМАЛЬНО СЖАТЫЙ JSON
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                };

                // Сериализация
                var json = JsonSerializer.Serialize(modelForFinalJSON, jsonOptions);
                byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

                // Сжатие GZIP
                var compressedStream = new MemoryStream();
                using (var gzip = new GZipStream(compressedStream, CompressionLevel.SmallestSize, leaveOpen: true))
                {
                    gzip.Write(jsonBytes, 0, jsonBytes.Length);
                }

                compressedStream.Position = 0;

                // Отдаём файл
                return File(
                    compressedStream,
                    "application/gzip",
                    "TestJSONFile.json.gz"
                );
            }





            //Console.WriteLine(finalJSON);
            return File("Not found Forestry", "application/json", "TestJSONFile.json");
        }

        [HttpGet(template: "test_get_json", Name = "test_get_json")]
        public IActionResult TestGetJSON()
        {
            List<CompartmentForJSON> compartmentsForJSON = dbCompartment.GetAllCompartmentsForJSON();
            List<SubcompartmentForJSON> subcompartmentsForJSON = dbSubcompartment.GetAllSubcompartmentsForJSON();
            
            foreach(CompartmentForJSON compartments in compartmentsForJSON)
            {
                compartments.SubcompartmentsForJSON = subcompartmentsForJSON.Where(u => u.NumKv == compartments.NumKv && u.NumLch == compartments.NumLch).ToList();
            }
            LeshozForJSON modelForFinalJSON = new LeshozForJSON();
            //modelForFinalJSON.SubcompartmentsForJSON = subcompartmentsForJSON;
            modelForFinalJSON.CompartmentsForJSON = compartmentsForJSON;

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,  // Включаем красивое форматирование
                //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull  // Игнорируем null значения
            };
            var jsonOptions = new Microsoft.AspNetCore.Http.Json.JsonOptions();

            var finalJSON = JsonSerializer.Serialize(modelForFinalJSON, options);
            //var jObject = JObject.Parse(finalJSON);
            //jObject["$type"] = "compartments"; // Переименовываем тип
            //return Content(jObject.ToString(), "application/json");
            byte[] bytes = Encoding.UTF8.GetBytes(finalJSON);
            var memoryStream = new MemoryStream(bytes);
            memoryStream.Position = 0;
            return File(memoryStream, "application/json", "TestJSONFile.json");
        }
        //[HttpGet(Name = "GetFirstSubcompartment")]
        //public Subcompartment GetFirst()
        //{
        //    var options = new JsonSerializerOptions
        //    {
        //        WriteIndented = true,  // Включаем красивое форматирование
        //        //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull  // Игнорируем null значения
        //    };
        //    Subcompartment FirstSubcompartment = db.GetFirstSubcompartment();
        //    Geometry FirstSubcompartmentPol = FirstSubcompartment.Geom;
        //    string geomToString = FirstSubcompartmentPol.ToString();
        //    SubcompartmentForJSON subcompartmentForJSON = new SubcompartmentForJSON(FirstSubcompartment);
        //    var jsonOptions = new Microsoft.AspNetCore.Http.Json.JsonOptions();

        //    string FirstSubcompartmentJSON = JsonSerializer.Serialize(FirstSubcompartment, options);
        //    Console.WriteLine(FirstSubcompartmentJSON);

        //    //var count = FirstSubcompartment.Geom.NumPoints;

        //    var matches = Regex.Matches(geomToString, @"([-\d.]+)\s+([-\d.]+)");
        //    List<СoordinatesForGeom> points = new List<СoordinatesForGeom>();

        //    foreach (Match match in matches)
        //    {
        //        double x = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        //        double y = double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        //        points.Add(new СoordinatesForGeom(x, y));
        //    }
        //    //foreach (var point in points)
        //    //{
        //    //    Console.WriteLine(point);
        //    //}
        //    subcompartmentForJSON.Geom = points;
        //    //string a = SubcompartmentToJSON(FirstSubcompartment);
        //    return FirstSubcompartment;
        //}
        //public string SubcompartmentToJSON(Subcompartment subcompartment)
        //{
        //    SubcompartmentForJSON subcompartmentForJSON = new SubcompartmentForJSON();
        //    var count = subcompartment.Geom.NumPoints;
        //    return "";
        //}
    }
}
