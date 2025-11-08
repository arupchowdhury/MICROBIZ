using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TG.DAL
{
    public class EmptyStringAttribute : Attribute
    {
        public String NullVal { get; set; }
        public EmptyStringAttribute()
        {
            if (NullVal == null)
                this.NullVal = "";
        }
    }
}
