using Ecommarce.Domain.Contracts.Repo;
using Ecommarce.Domain.Contracts.UOW;
using Ecommarce.Domain.Models;
using Ecommarce.Persistance.Contexts;
using Ecommarce.Persistance.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Persistance.UOW
{
    public class UnitOfWork (StoreDbContext context) : IUnitofwork
    {
        private readonly Dictionary<string, object> _repos = [];
        public IGenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var Typename = typeof(TEntity).Name;

            if (_repos.ContainsKey(Typename))
                return (IGenaricRepository<TEntity,TKey>) _repos[Typename];

            else
            {
                var repo = new GenericRepository<TEntity, TKey>(context);
                _repos.Add(Typename, repo);
                return repo;
            }


        }

        public async Task<int> SaveChangesAsync()
        {

            return await context.SaveChangesAsync();
        }
    }
}
