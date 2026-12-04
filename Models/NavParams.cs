using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class NavParams
    {
        public record BPageParam(int AId, string AName);   // A → B 传的参数
        public record CPageParam(int AId, string AName);   // A → C 传的参数
    }
}
