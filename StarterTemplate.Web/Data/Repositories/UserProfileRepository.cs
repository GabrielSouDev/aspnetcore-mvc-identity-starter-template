using StarterTemplate.Web.Data.Persistence;
using StarterTemplate.Web.Interfaces.Repositories;
using StarterTemplate.Web.Models.Entities.User;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace StarterTemplate.Web.Data.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public UserProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserProfile entity)
        {
            await _context.UserProfiles.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<UserProfile> entities)
        {
            await _context.UserProfiles.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync(Expression<Func<UserProfile, bool>>? predicate = null)
            => predicate is null
                ? await _context.UserProfiles.CountAsync()
                : await _context.UserProfiles.CountAsync(predicate);

        public async Task DeleteAsync(Guid id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is not null)
            {
                entity.Deactivate();
                _context.UserProfiles.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(UserProfile entity)
        {
            entity.Deactivate();
            _context.UserProfiles.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<UserProfile> entities)
        {
            foreach (var entity in entities)
            {
                entity.Deactivate();
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Expression<Func<UserProfile, bool>> predicate)
            => await _context.UserProfiles.AnyAsync(predicate);

        public async Task<IEnumerable<UserProfile>> FindAsync(Expression<Func<UserProfile, bool>> predicate)
            => await _context.UserProfiles.Where(predicate).ToListAsync();

        public async Task<UserProfile?> FirstOrDefaultAsync(Expression<Func<UserProfile, bool>> predicate)
            => await _context.UserProfiles.FirstOrDefaultAsync(predicate);

        public async Task<IEnumerable<UserProfile>> GetAllAsync(int? page = null, int? pageSize = null)
        {
            var query = _context.UserProfiles.AsQueryable();

            if (page.HasValue && pageSize.HasValue)
                query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);

            return await query.ToListAsync();
        }

        public async Task<UserProfile?> GetByIdAsync(Guid id)
            => await _context.UserProfiles.FindAsync(id);

        public async Task UpdateAsync(UserProfile entity)
        {
            entity.Touch();
            _context.UserProfiles.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}