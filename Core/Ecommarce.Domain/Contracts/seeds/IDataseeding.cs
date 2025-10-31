using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Domain.Contracts.seeds
{
    public interface IDataseeding
    {
        Task DataSeedAsync();

    }
}
