using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.BLL.Models
{
    public class ResultDto<T>
    {
        public T? Value { get; set; }
        public bool Status { get; set; }
        public IEnumerable<string> Descriptions { get; set; }=new List<string>();
    }
}
