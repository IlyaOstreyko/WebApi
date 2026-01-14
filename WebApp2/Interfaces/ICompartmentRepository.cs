using WebApp2.ModelsForJSON;

namespace WebApp2.Interfaces
{
    public interface ICompartmentRepository <T> where T : class
    {
        List<T> GetAllCompartments();
        List<CompartmentForJSON> GetAllCompartmentsForJSON();
    }
}
