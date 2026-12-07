using GYMSystem_Part04.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part04.Repositories
{
    public interface IMemberShipRepository
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default);


    }
}
