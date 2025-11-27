using Microsoft.EntityFrameworkCore;
using NZWalks.Data;
using NZWalks.Models.Domains;

namespace NZWalks.Repositories
{
    public class SQLRegionRepository : IRegionRepository
    {
        public SQLRegionRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public NZWalksDbContext dbContext;

        public async Task<List<Region>> GetAllRegionsAsync()
        {
            var regions = await dbContext.Regions.ToListAsync();
            return regions;
        }

        public async Task<Region?> GetRegionAsync(Guid id)
        {
            return await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Region> CreateAsync(Region region)
        {
            await dbContext.AddAsync(region);
            await dbContext.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> UpdateAsync(Guid id, Region region)
        {
            var existingregion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            if (existingregion == null)
                return null;
            existingregion = region;
            // existingregion.Code = region.Code;
            //existingregion.Name = region.Name;
            // existingregion.RegionImageUrl = region.RegionImageUrl;

            await dbContext.SaveChangesAsync();
            return existingregion;



        }

        public async Task<Region?> DeleteAsync(Guid id)
        {
            var existingRegion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (existingRegion == null) return null;
            dbContext.Regions.Remove(existingRegion);
            await dbContext.SaveChangesAsync();
            return existingRegion;
        }
    }
}
