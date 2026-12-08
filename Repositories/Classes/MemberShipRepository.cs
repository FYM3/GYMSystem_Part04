using GYMSystem_Part04.Context;
using GYMSystem_Part04.Entites;
using GYMSystem_Part04.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part04.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDBContext context;
        public MemberShipRepository(GymDBContext dBContext)
        {
            this.context = dBContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
            return await context.MemberShips.AnyAsync(expression, ct);
        }
    }
}
