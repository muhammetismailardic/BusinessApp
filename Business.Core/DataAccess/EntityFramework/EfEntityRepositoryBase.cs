using BusinessApp.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessApp.Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
        where TEntity : class, IEntity, new()
        where TContext : DbContext
    {
        private readonly TContext _context;

        public EfEntityRepositoryBase(TContext context)
        {
            _context = context;
        }

        public virtual async Task CreateAsync(TEntity entity)
        {
            var addedEntity = _context.Entry(entity);

            addedEntity.State = EntityState.Added;
            await _context.SaveChangesAsync();
        }
        public virtual async Task DeleteAsync(TEntity entity)
        {
            var trackedEntity = FindTrackedEntity(entity);
            var deletedEntity = trackedEntity == null
                ? _context.Entry(entity)
                : _context.Entry(trackedEntity);

            deletedEntity.State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }
        public virtual async Task<ICollection<TEntity>> GetListWithIncludesAsync(Expression<Func<TEntity, bool>> predicate = null, params Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> entityQuery;
            if (predicate == null)
            {
                entityQuery = _context.Set<TEntity>();
            }
            else
            {
                entityQuery = _context.Set<TEntity>().Where(predicate);
            }

            foreach (var include in includes)
            {
                entityQuery = include(entityQuery);
            }

            return await entityQuery.ToListAsync();
        }
        public virtual async Task<TEntity> GetWithInludesAsync(Expression<Func<TEntity, bool>> predicate, params Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> entityQuery = _context.Set<TEntity>().Where(predicate);

            foreach (var include in includes)
            {
                entityQuery = include(entityQuery);
            }

            return await entityQuery.SingleOrDefaultAsync();
        }
        public virtual async Task UpdateAsync(TEntity entity)
        {
            DetachTrackedEntity(entity);
            var updatedEntity = _context.Entry(entity);

            updatedEntity.State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private TEntity FindTrackedEntity(TEntity entity)
        {
            var key = _context.Model.FindEntityType(typeof(TEntity))?.FindPrimaryKey();
            if (key == null)
            {
                return null;
            }

            var keyValues = key.Properties
                .Select(property => property.PropertyInfo?.GetValue(entity))
                .ToArray();

            return _context.ChangeTracker
                .Entries<TEntity>()
                .FirstOrDefault(entry => key.Properties
                    .Select(property => property.PropertyInfo?.GetValue(entry.Entity))
                    .SequenceEqual(keyValues))?.Entity;
        }

        private void DetachTrackedEntity(TEntity entity)
        {
            var trackedEntity = FindTrackedEntity(entity);
            if (trackedEntity != null && !ReferenceEquals(trackedEntity, entity))
            {
                _context.Entry(trackedEntity).State = EntityState.Detached;
            }
        }
    }
}
