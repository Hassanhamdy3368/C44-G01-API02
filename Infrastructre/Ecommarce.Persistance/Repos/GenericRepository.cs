using Ecommarce.Domain.Contracts.Repo;
using Ecommarce.Domain.Models;
using Ecommarce.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Persistance.Repos
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext context) : IGenaricRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await context.Set<TEntity>().ToListAsync();


        public async Task<TEntity> GetByIdAsync(TKey id) => await context.Set<TEntity>().FindAsync(id);

        public void Add(TEntity entity) => context.Set<TEntity>().Add(entity);


        public void Update(TEntity entity) => context.Set<TEntity>().Update(entity);


        public void Delete(TEntity entity) => context.Set<TEntity>().Remove(entity);


    }
}
