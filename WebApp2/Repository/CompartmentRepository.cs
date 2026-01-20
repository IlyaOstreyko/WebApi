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

            List<ForestCulturesArea> forestCulturesAreas = _applicationContext.ForestCulturesAreas.ToList();
            List<ForestCulturesAreaForJSON> forestCulturesAreasForJSON = new List<ForestCulturesAreaForJSON>();
            if (forestCulturesAreas != null)
            {
                foreach (ForestCulturesArea forestCulturesArea in forestCulturesAreas)
                {
                    ForestCulturesAreaForJSON forestCulturesAreaForJSON = new ForestCulturesAreaForJSON(forestCulturesArea);
                    forestCulturesAreasForJSON.Add(forestCulturesAreaForJSON);
                }
            }
            foreach (Compartment compartment in compartments)
            {
                CompartmentForJSON compartmentForJSON = new CompartmentForJSON(compartment);
                compartmentForJSON.ForestCulturesAreasForJSON = forestCulturesAreasForJSON.Where(u => u.NumKv == compartmentForJSON.NumKv.ToString() && u.NumLch == compartmentForJSON.NumLch).ToList();
                compartmentsForJSON.Add(compartmentForJSON);
            }
            return compartmentsForJSON;
        }
    }
}
