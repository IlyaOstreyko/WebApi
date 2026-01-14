using WebApp2.Contexts;
using WebApp2.Interfaces;
using WebApp2.Models;
using WebApp2.Models_leshoz;

namespace WebApp2.Repository
{
    public class ForestryRepository : IForestryRepository<Forestry>
    {
        private MgisForestryListContext _mgisForestryListContext;
        public ForestryRepository()
        {
            //string currentDirectory = Directory.GetCurrentDirectory();
            _mgisForestryListContext = new MgisForestryListContext();
            //var config = new MapperConfiguration(cfg => cfg.CreateMap<TestQuestion, TestQuestionDataModel>().ReverseMap()
            //.ForMember("FullImageQuestion", opt => opt.MapFrom(c => currentDirectory + "\\" + c.ImageQuestion)));
            //_mapper = new Mapper(config);
        }
        public List<Forestry> GetAllForestryList()
        {
            var forestryList = _mgisForestryListContext.ForestryLists.ToList();

            if (forestryList is null)
            {
                return forestryList;
            }

            return forestryList;
        }
        public void EditZeroZero()
        {
            var forestryList = _mgisForestryListContext.ForestryLists.ToList();
            var newForestryList = forestryList;
            foreach (Forestry newForestry in newForestryList)
            {
                newForestry.Code *= 100;
            }


            foreach (Forestry forestry in forestryList)
            {
                _mgisForestryListContext.ForestryLists.Remove(forestry);
            }


            foreach (Forestry newForestry in newForestryList)
            {
                _mgisForestryListContext.ForestryLists.Add(newForestry);
            }
            _mgisForestryListContext.SaveChanges();
        }

        public Forestry? GetForestry(long code)
        {
            var forestry = _mgisForestryListContext.ForestryLists.FirstOrDefault(u => u.Code == code);
            if (forestry == null)
            {
                return null;
            }


            return forestry;
        }
    }
}
