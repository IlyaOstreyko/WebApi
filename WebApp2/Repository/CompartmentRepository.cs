using NetTopologySuite.Geometries;
using WebApp2.Contexts;
using WebApp2.Interfaces;
using WebApp2.Models;
using WebApp2.ModelsForJSON;

namespace WebApp2.Repository
{
    public class CompartmentRepository : ICompartmentRepository<Compartment>
    {
        private BaseLeshozContext _applicationContext;
        public CompartmentRepository()
        {
            //string currentDirectory = Directory.GetCurrentDirectory();
            _applicationContext = new BaseLeshozContext();
            //var config = new MapperConfiguration(cfg => cfg.CreateMap<TestQuestion, TestQuestionDataModel>().ReverseMap()
            //.ForMember("FullImageQuestion", opt => opt.MapFrom(c => currentDirectory + "\\" + c.ImageQuestion)));
            //_mapper = new Mapper(config);
        }
        public CompartmentRepository(string nameDB)
        {
            _applicationContext = new BaseLeshozContext(nameDB);
        }
        public List<Compartment> GetAllCompartments()
        {
            List<Compartment> compartments = new List<Compartment>();
            compartments = _applicationContext.Compartments.ToList();

            if (compartments is null)
            {
                return compartments;
            }

            return compartments;
        }

        public List<CompartmentForJSON> GetAllCompartmentsForJSON()
        {
            List<Compartment> compartments = _applicationContext.Compartments.ToList();
            List<CompartmentForJSON> compartmentsForJSON = new List<CompartmentForJSON>();

            if (compartments is null)
            {
                return compartmentsForJSON;
            }

            for (int i = 0; i < compartments.Count; i++)
            {
                CompartmentForJSON compartmentForJSON = new CompartmentForJSON(compartments[i]);
                var compartmentGeom = compartments[i].Geom;
                if (compartmentGeom != null)
                {
                    List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(compartmentGeom);
                    compartmentForJSON.Geom = coordinates;
                    compartmentsForJSON.Add(compartmentForJSON);
                }
                
            }
            return compartmentsForJSON;
        }
    }
}
