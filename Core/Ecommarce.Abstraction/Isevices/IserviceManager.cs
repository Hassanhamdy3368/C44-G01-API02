using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Abstraction.Isevices
{
    public interface IserviceManager
    {
        public IProductService ProductService { get; }
    }
}
