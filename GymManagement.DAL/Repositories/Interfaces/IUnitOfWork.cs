using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
        
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        ISessionRepository SessionRepository { get; }
        IMembershipRepository MembershipRepository { get; }

        IBookingRepository BookingRepository { get; }
    }
}
