namespace WebApp2.Interfaces
{
    public interface IForestryRepository <T> where T : class
    {
        List<T> GetAllForestryList();
        T? GetForestry(long code);
        void EditZeroZero();
    }
}
