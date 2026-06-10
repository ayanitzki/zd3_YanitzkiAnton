using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_YanitzkiAnton
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quant { get; set; }
        public string Article { get; set; }
        public string Category { get; set; }

        private readonly List<Product> Products = new List<Product>();
        private readonly Dictionary<string, Product> ProductsDict = new Dictionary<string, Product>();

        public List<Product> RelatedItems()
        {
            return Products;
        }


        //Свойство для удобного вывода качества в DataGrid WPF
        public double QualityProperty()
        {
            return GetQuality;
        }

        //Конструктор
        public Product(string name, double price, int quant, string article, string category)
        {
            Name = name;
            Price = price;
            Quant = quant;
            Article = article;
            Category = category;
        }
        public Product()
        {

        }

        public virtual double GetQuality
        {
            get
            {
                if (Quant <= 0) return 0;
                return Price / Quant;
            }
        }

        //Вывод информации об объекте
        public virtual string PrintInfo()
        {
            return $"Товар: {Name}\nАртикул: {Article}\nКатегория: {Category}\n" +
                   $"Цена: {Price} руб.\nКоличество: {Quant} шт.\nКачество Q: {GetQuality:F2}";
        }
        //1. Основной метод: Добавление готового объекта
        public void AddProduct(Product product)
        {
            if (product == null) return;
            Products.Add(product);
            if (!ProductsDict.ContainsKey(product.Article))
                ProductsDict.Add(product.Article, product);
        }
        //2. Перегрузка 1: Добавление по параметрам (создание внутри)
        public void AddProduct(string name, double price, int quantity, string sku, string category)
        {
            var product = new Product(name, price, quantity, sku, category);
            AddProduct(product);
        }
        //3. Перегрузка 2: Добавление готового объекта с изменением его количества
        public void AddProduct(Product product, int extraQuantity)
        {
            if (product == null) return;
            product.Quant += extraQuantity;
            AddProduct(product);
        }
        //1. Основной метод: Удаление по ссылке на объект
        public bool RemoveProduct(Product product)
        {
            if (product == null) return false;
            ProductsDict.Remove(product.Article);
            return Products.Remove(product);
        }
        //2. Перегрузка 1: Удаление по строковому артикулу (Sku) через LINQ
        public bool RemoveProduct(string article)
        {
            var product = Products.FirstOrDefault(p => p.Article.Equals(article, StringComparison.OrdinalIgnoreCase));
            if (product != null)
            {
                return RemoveProduct(product);
            }
            return false;
        }
        //3. Перегрузка 2: Удаление по порядковому индексу в списке
        public bool RemoveProduct(int index)
        {
            if (index >= 0 && index < Products.Count)
            {
                var product = Products[index];
                return RemoveProduct(product);
            }
            return false;
        }
        public List<Product> GetSortedRelatedProducts()
        {
            return Products.OrderByDescending(p => p.Price).ToList();
        }
    }
}
