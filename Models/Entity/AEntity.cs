using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entity
{
    public class AEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<BEntity> Bs { get; set; } = new();
        public List<CEntity> Cs { get; set; } = new();
    }
}
