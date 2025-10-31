using Ecommarce.Domain.Contracts.Repo;
using Ecommarce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Domain.Contracts.UOW
{
    public interface IUnitofwork
    {

        IGenaricRepository<TEntity, TKey> GetRepository<TEntity,TKey>()
            where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync();


    }
}
