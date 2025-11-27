
using Microsoft.EntityFrameworkCore;
using NZWalks.Data;
using NZWalks.Models.Domains;

namespace NZWalks.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Walk> CreateAsync(Walk walkDomain)
        {
            await dbContext.Walks.AddAsync(walkDomain);
            await dbContext.SaveChangesAsync();
            return walkDomain;


        }



        public async Task<List<Walk>> GetAllAsync()
        {
            var walks = await dbContext.Walks.Include(x => x.Difficulty).Include("Region").ToListAsync();
            return walks;
        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
            var walk = await dbContext.Walks
                .Include(x => x.Difficulty)
                .Include("Region")
                .FirstOrDefaultAsync(x => x.Id == id);
            return walk;
        }

        public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
        {
            var currentWalk = await dbContext.Walks
                .FirstOrDefaultAsync(x => x.Id == id);

            if (currentWalk == null)
                return null;


            currentWalk.Name = walk.Name;
            currentWalk.Difficulty = walk.Difficulty;
            currentWalk.description = walk.description;
            currentWalk.WalkImageUrl = walk.WalkImageUrl;
            currentWalk.RegionId = walk.RegionId;
            currentWalk.LengthInKm = walk.LengthInKm;

            await dbContext.SaveChangesAsync();
            return currentWalk;


        }
        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var walk = await GetByIdAsync(id);
            if (walk == null) return null;

            dbContext.Walks.Remove(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }
    }
}
