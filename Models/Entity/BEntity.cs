using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entity
{
    public class BEntity
    {
        public int Id { get; set; }
        public int AId { get; set; }          // 外键 → A 表
        public string Title { get; set; } = "";
    }
}
