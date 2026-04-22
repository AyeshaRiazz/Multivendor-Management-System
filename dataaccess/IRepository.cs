namespace MultiVendorSystem.DataAccess
{
    /// <summary>
    /// Generic repository contract.
    /// Demonstrates: Abstraction via interface.
    /// </summary>
    public interface IRepository<T>
    {
        void Add(T entity);
        T GetById(int id);
        void Update(T entity);
        void Delete(int id);
    }
}