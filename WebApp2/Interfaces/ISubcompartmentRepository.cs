using WebApp2.ModelsForJSON;

namespace WebApp2.Interfaces
{
    public interface ISubcompartmentRepository<T> where T : class
    {
        List<T> GetAllSubcompartments();
        List<SubcompartmentForJSON> GetAllSubcompartmentsForJSON();
        T GetFirstSubcompartment();
    }
}
