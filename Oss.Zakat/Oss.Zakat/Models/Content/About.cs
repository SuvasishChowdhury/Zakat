using Oss.Zakat.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Content
{
    public class About : CoreModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
