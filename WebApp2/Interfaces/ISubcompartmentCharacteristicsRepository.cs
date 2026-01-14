using WebApp2.ModelsForJSON;

namespace WebApp2.Interfaces
{
    public interface ISubcompartmentCharacteristicsRepository<T> where T : class
    {
        List<T> GetAllSubcompartmentCharacteristics();
        List<SubcompartmentCharacteristicsForJSON> GetAllSubcompartmentCharacteristicsForJSON();
    }
}
