using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Domain.Entities
{
    public class Building : BaseEntity
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public ICollection<Unit> Units { get; set; }
    }
}
