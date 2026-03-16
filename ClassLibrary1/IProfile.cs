using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public interface IProfile
    {
        IEnumerable<Partner> GetPartners();
        void AddPartner(Partner partner);
        void UpdatePartner(Partner partner);
        void RemovePartner(Partner partner);
        void ExtractDataToFile(string filePath);
        IEnumerable<PartnerType> GetPartnerTypes();
        IEnumerable<PartnerProduct> GetPartnerHistory(Partner partner);
        IEnumerable<Product> GetProducts();
        void AddHistory(PartnerProduct history);
        void UpdateHistory(PartnerProduct history);
        void RemoveHistory(PartnerProduct history);

    }
}
