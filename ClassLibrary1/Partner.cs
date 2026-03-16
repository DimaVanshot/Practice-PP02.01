using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ClassLibrary1
{
    public class Partner
    {
        public int Id { get; set; }
        public int PartnerTypeId { get; set; }
        public PartnerType PartnerType { get; set; }

        public string Name { get; set; }
        public string DirectorName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int Rating { get; set; }

        public List<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();

        [NotMapped]
        public string DisplayTitle => $"{PartnerType?.TypeName} | {Name}";

        [NotMapped]
        public int Discount
        {
            get
            {
                int totalSales = PartnerProducts?.Sum(p => p.Quantity) ?? 0;

                if (totalSales >= 300000) return 15;
                if (totalSales >= 50000) return 10;
                if (totalSales >= 10000) return 5;
                return 0;
            }
        }
    }
}