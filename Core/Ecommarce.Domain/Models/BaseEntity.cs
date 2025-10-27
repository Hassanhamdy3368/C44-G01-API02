using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Domain.Models
{
    public class BaseEntity<Tkey>
    {
        


        public Tkey Id { get; set; }
    }
}
