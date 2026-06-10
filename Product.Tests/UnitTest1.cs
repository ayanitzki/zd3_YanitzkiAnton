using Microsoft.VisualStudio.TestTools.UnitTesting;
using zd3_YanitzkiAnton;

namespace Product.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var baseProduct = new zd3_YanitzkiAnton.Product("Тест базовый", 200, 100, "1222", "Категория");

            double actq = baseProduct.GetQuality;

            double expq = 2;

            Assert.AreEqual(expq, actq, 0.001, "Базовое качество q расчитано неверно");
        }
    }
}
