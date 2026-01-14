using WebApp2.Interfaces;
using WebApp2.Models;
using Microsoft.EntityFrameworkCore;
using WebApp2;
using Humanizer;
using System;
using System.Text.Json;
using NetTopologySuite.Geometries;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using WebApp2.Contexts;
using WebApp2.ModelsForJSON;
namespace WebApp2.Repository
{
    public class SubcompartmentRepository : ISubcompartmentRepository<Subcompartment>
    {
        private BaseLeshozContext _applicationContext;
        public SubcompartmentRepository()
        {
            //string currentDirectory = Directory.GetCurrentDirectory();
            _applicationContext = new BaseLeshozContext();
            //var config = new MapperConfiguration(cfg => cfg.CreateMap<TestQuestion, TestQuestionDataModel>().ReverseMap()
            //.ForMember("FullImageQuestion", opt => opt.MapFrom(c => currentDirectory + "\\" + c.ImageQuestion)));
            //_mapper = new Mapper(config);
        }
        public SubcompartmentRepository(string nameDB)
        {
            _applicationContext = new BaseLeshozContext(nameDB);
        }

        public List<Subcompartment> GetAllSubcompartments()
        {
            //List<TestQuestionDataModel> questionsDM = _applicationContext.TestQuestionDataModels.ToList();
            //Subcompartment SubcompartmentsFirst = _applicationContext.Subcompartments.First();
            //var SubcompartmentsFirstGeom = SubcompartmentsFirst.Geom;

            List<Subcompartment> Subcompartments = _applicationContext.Subcompartments.ToList();

            if (Subcompartments is null)
            {
                return Subcompartments;
            }

            //testQuestions = _mapper.Map<IEnumerable<TestQuestion>>(questionsDM).ToList();

            return Subcompartments;
        }

        public List<SubcompartmentForJSON> GetAllSubcompartmentsForJSON()
        {
            //var options = new JsonSerializerOptions
            //{
            //    WriteIndented = true,  // Включаем красивое форматирование
            //    //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull  // Игнорируем null значения
            //};
            //List<string> SubcompartmentsJSON = new List<string>();
            
            List<Subcompartment> subcompartments = _applicationContext.Subcompartments.ToList();
            List<SubcompartmentForJSON> subcompartmentsForJSON= new List<SubcompartmentForJSON>();

            if (subcompartments is null)
            {
                return subcompartmentsForJSON;
            }

            for (int i = 0; i < subcompartments.Count; i++)
            {
                SubcompartmentForJSON subcompartmentForJSON = new SubcompartmentForJSON(subcompartments[i]);

                Geometry subcompartmentGeom = subcompartments[i].Geom;
                List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(subcompartmentGeom);
                subcompartmentForJSON.Geom = coordinates;
                subcompartmentsForJSON.Add(subcompartmentForJSON);
            }
            return subcompartmentsForJSON;
        }

        public Subcompartment GetFirstSubcompartment()
        {
            //List<TestQuestionDataModel> questionsDM = _applicationContext.TestQuestionDataModels.ToList();
            Subcompartment SubcompartmentsFirst = _applicationContext.Subcompartments.First();
            var SubcompartmentsFirstGeom = SubcompartmentsFirst.Geom;

            
            
            return SubcompartmentsFirst;
        }
        
    }
}
