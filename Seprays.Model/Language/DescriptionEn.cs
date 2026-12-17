using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Language
{
    public class DescriptionEn : Attribute
    {
        public string Description { get; set; }
        public DescriptionEn(string data)
        {
            Description = data;
        }
        public DescriptionEn() { }
    }

}
