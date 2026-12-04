using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entity
{
    public class CEntity
    {
        public int Id { get; set; }
        public int AId { get; set; }          // 外键 → A 表
        public string Content { get; set; } = "";
    }
}
