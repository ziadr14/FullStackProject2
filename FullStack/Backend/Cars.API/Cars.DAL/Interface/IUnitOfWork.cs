using System;
using System.Threading.Tasks;

public interface IUnitOfWork : IDisposable
{
    ICarRepository Cars { get; }
    IBrandRepository Brands { get; }
    IOrderRepository Orders { get; }
    Task<int> CompleteAsync();
}
