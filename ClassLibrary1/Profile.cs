using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Profile : IProfile
    {
        public ApplicationContext Context { get; private set; }
        public Profile(ApplicationContext context)
        {
            Context = context;
        }

        public IEnumerable<Partner> GetPartners()
        {
            return Context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.PartnerProducts)
                .OrderBy(p => p.Id)
                .ToList();
        }

        public void AddPartner(Partner partner)
        {
            Context.Partners.Add(partner);
            Context.SaveChanges();
        }

        public void UpdatePartner(Partner partner)
        {
            Context.Partners.Update(partner);
            Context.SaveChanges();
        }
        public void RemovePartner(Partner partner)
        {
            Context.Partners.Remove(partner);
            Context.SaveChanges();
        }
        public void ExtractDataToFile(string filePath)
        {
            var partners = GetPartners().ToList();
            var lines = new List<string>();

            lines.Add("Тип партнера;Наименование;Директор;Телефон;Email;Рейтинг;Скидка");

            foreach (var p in partners)
            {
                lines.Add($"{p.PartnerType?.TypeName};{p.Name};{p.DirectorName};{p.Phone};{p.Email};{p.Rating};{p.Discount}%");
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public IEnumerable<PartnerType> GetPartnerTypes()
        {
            return Context.PartnerTypes.ToList();
        }

        public IEnumerable<PartnerProduct> GetPartnerHistory(Partner partner)
        {
            return Context.PartnerProducts
                .Include(pp => pp.Product)
                .Where(pp => pp.PartnerId == partner.Id)
                .OrderByDescending(pp => pp.SaleDate)
                .ToList();
        }
        public IEnumerable<Product> GetProducts()
        {
            return Context.Products.ToList();
        }

        public void AddHistory(PartnerProduct history)
        {
            Context.PartnerProducts.Add(history);
            Context.SaveChanges();
        }

        public void UpdateHistory(PartnerProduct history)
        {
            Context.PartnerProducts.Update(history);
            Context.SaveChanges();
        }

        public void RemoveHistory(PartnerProduct history)
        {
            Context.PartnerProducts.Remove(history);
            Context.SaveChanges();
        }
    }
}
