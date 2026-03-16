using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;


namespace ClassLibrary1.Tests
{
    [TestClass()]
    public class ProfileTests
    {
        private Profile test_app = new Profile(new ApplicationContext());
        private IDbContextTransaction _transaction;

        [TestInitialize]
        public void Init()
        {
            _transaction = test_app.Context.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            test_app.Context.Dispose();
        }

        [TestMethod()]
        public void AddPartnerTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;

            var partner = new Partner
            {
                Name = "Test Partner",
                Rating = 10,
                DirectorName = "Иванов",
                PartnerTypeId = validTypeId
            };

            test_app.AddPartner(partner);

            var empRes = test_app.Context.Partners.FirstOrDefault(e => e.Name == "Test Partner");
            Assert.IsNotNull(empRes);
            Assert.AreEqual(partner.Name, empRes.Name);
            Assert.AreEqual(partner.Rating, empRes.Rating);
        }

        [TestMethod()]
        public void UpdatePartnerTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;

            var partner = new Partner { Name = "Old Name", Rating = 5, PartnerTypeId = validTypeId };
            test_app.Context.Partners.Add(partner);
            test_app.Context.SaveChanges();

            partner.Name = "New Name";
            test_app.UpdatePartner(partner);

            var empRes = test_app.Context.Partners.FirstOrDefault(e => e.Id == partner.Id);
            Assert.IsNotNull(empRes);
            Assert.AreEqual("New Name", empRes.Name);
        }

        [TestMethod()]
        public void GetPartnersTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;

            test_app.Context.Partners.Add(new Partner { Name = "Test Get Partner", Rating = 1, PartnerTypeId = validTypeId });
            test_app.Context.SaveChanges();

            var result = test_app.GetPartners().ToList();

            Assert.IsTrue(result.Count > 0);
            Assert.IsNotNull(result.FirstOrDefault(p => p.Name == "Test Get Partner"));
        }

        [TestMethod()]
        public void GetPartnerTypesTest()
        {
            test_app.Context.PartnerTypes.Add(new PartnerType { TypeName = "Test Type" });
            test_app.Context.SaveChanges();

            var result = test_app.GetPartnerTypes().ToList();

            Assert.IsTrue(result.Count > 0);
            Assert.IsNotNull(result.FirstOrDefault(t => t.TypeName == "Test Type"));
        }

        [TestMethod()]
        public void GetPartnerHistoryTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;

            var partner = new Partner { Name = "History Partner", Rating = 1, PartnerTypeId = validTypeId };

            var product = new Product { Name = "Test Product", Article = "T-01", MinPrice = 100 };

            test_app.Context.Partners.Add(partner);
            test_app.Context.Products.Add(product);
            test_app.Context.SaveChanges();

            var history = new PartnerProduct
            {
                PartnerId = partner.Id,
                ProductId = product.Id,
                Quantity = 55,
                SaleDate = System.DateTime.Now
            };
            test_app.Context.PartnerProducts.Add(history);
            test_app.Context.SaveChanges();

            var result = test_app.GetPartnerHistory(partner).ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(55, result[0].Quantity);
        }
        [TestMethod()]
        public void RemovePartnerTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;
            var partner = new Partner { Name = "Partner To Delete", Rating = 5, PartnerTypeId = validTypeId };

            test_app.Context.Partners.Add(partner);
            test_app.Context.SaveChanges();

            test_app.RemovePartner(partner);

            var deletedPartner = test_app.Context.Partners.FirstOrDefault(p => p.Id == partner.Id);
            Assert.IsNull(deletedPartner, "Партнер не был удален из базы данных!");
        }
        [TestMethod()]
        public void GetProductsTest()
        {
            test_app.Context.Products.Add(new Product { Name = "Test Product 1", Article = "P-01", MinPrice = 100 });
            test_app.Context.Products.Add(new Product { Name = "Test Product 2", Article = "P-02", MinPrice = 200 });
            test_app.Context.SaveChanges();

            var products = test_app.GetProducts().ToList();

            Assert.IsTrue(products.Count >= 2, "Товары не были получены из базы.");
            Assert.IsNotNull(products.FirstOrDefault(p => p.Name == "Test Product 1"), "Нужный товар не найден.");
        }

        [TestMethod()]
        public void AddHistoryTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;
            var partner = new Partner { Name = "Add History Partner", Rating = 5, PartnerTypeId = validTypeId };
            var product = new Product { Name = "History Product", Article = "HP", MinPrice = 10 };

            test_app.Context.Partners.Add(partner);
            test_app.Context.Products.Add(product);
            test_app.Context.SaveChanges();

            var history = new PartnerProduct
            {
                PartnerId = partner.Id,
                ProductId = product.Id,
                Quantity = 1000,
                SaleDate = System.DateTime.Now
            };
            test_app.AddHistory(history);

            var savedHistory = test_app.Context.PartnerProducts
                                       .FirstOrDefault(h => h.PartnerId == partner.Id && h.Quantity == 1000);

            Assert.IsNotNull(savedHistory, "История не была добавлена.");
            Assert.AreEqual(1000, savedHistory.Quantity, "Количество не совпадает.");
        }

        [TestMethod()]
        public void UpdateHistoryTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;
            var partner = new Partner { Name = "Update History Partner", Rating = 5, PartnerTypeId = validTypeId };
            var product = new Product { Name = "Update Product", Article = "UP", MinPrice = 10 };

            test_app.Context.Partners.Add(partner);
            test_app.Context.Products.Add(product);
            test_app.Context.SaveChanges();

            var history = new PartnerProduct
            {
                PartnerId = partner.Id,
                ProductId = product.Id,
                Quantity = 50, 
                SaleDate = System.DateTime.Now
            };
            test_app.Context.PartnerProducts.Add(history);
            test_app.Context.SaveChanges();

            history.Quantity = 5000;
            test_app.UpdateHistory(history);

            var updatedHistory = test_app.Context.PartnerProducts.FirstOrDefault(h => h.Id == history.Id);
            Assert.IsNotNull(updatedHistory);
            Assert.AreEqual(5000, updatedHistory.Quantity, "Обновление количества не сработало.");
        }

        [TestMethod()]
        public void RemoveHistoryTest()
        {
            int validTypeId = test_app.Context.PartnerTypes.First().Id;
            var partner = new Partner { Name = "Delete History Partner", Rating = 5, PartnerTypeId = validTypeId };
            var product = new Product { Name = "Delete Product", Article = "DP", MinPrice = 10 };

            test_app.Context.Partners.Add(partner);
            test_app.Context.Products.Add(product);
            test_app.Context.SaveChanges();

            var history = new PartnerProduct
            {
                PartnerId = partner.Id,
                ProductId = product.Id,
                Quantity = 777,
                SaleDate = System.DateTime.Now
            };
            test_app.Context.PartnerProducts.Add(history);
            test_app.Context.SaveChanges();

            test_app.RemoveHistory(history);

            var deletedHistory = test_app.Context.PartnerProducts.FirstOrDefault(h => h.Id == history.Id);
            Assert.IsNull(deletedHistory, "Запись истории не была удалена из БД.");
        }
    }
}