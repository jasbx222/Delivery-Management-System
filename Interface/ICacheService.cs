namespace DeliveryManagementSystem.Interface
{
    /// <summary>
    /// Provides a simple caching contract for application data.
    /// </summary>
    public interface ICacheService
    {
        Task<T?> GetData<T>(string key);

        Task SetData<T>(
            string key,
            T data,
            TimeSpan expiration);

        Task RemoveData(string key);
    }
}