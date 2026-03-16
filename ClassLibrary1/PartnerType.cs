using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class PartnerType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public List<Partner> Partners { get; set; } = new List<Partner>();
    }
}
