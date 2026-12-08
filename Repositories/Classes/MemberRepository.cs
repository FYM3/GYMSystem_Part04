using GYMSystem_Part04.Context;
using GYMSystem_Part04.Entites;
using GYMSystem_Part04.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GYMSystem_Part04.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDBContext gymDBContext;

        public MemberRepository(GymDBContext gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }


        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDBContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymDBContext.Members.FindAsync(id, ct);
        }
    }
}
