using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_YanitzkiAnton
{
    public class AgedProduct : Product
    {
        public int ProductionYear { get; set; }
        public int WarrantyMonths { get; set; }
        public bool IsFragile { get; set; }

        public AgedProduct(string name, double price, int quant, string article, string category,int productionYear, int warrantyMonths, bool isFragile): base(name, price, quant, article, category)
        {
            ProductionYear = productionYear;
            WarrantyMonths = warrantyMonths;
            IsFragile = isFragile;
        }

        public override double GetQuality
        {
            get
            {
                double baseQuality = base.GetQuality;
                int currentYear = DateTime.Now.Year;
                return baseQuality + 0.5 * (currentYear - ProductionYear);
            }
        }
        public override string PrintInfo()
        {
            string fragileStr;
            if (IsFragile)
            {
                fragileStr = "Да";
            }
            else
            {
                fragileStr = "Нет";
            }

            return $"Товар с годом выпуска\nНаименование: {Name}\nАртикул: {Article}\n" +
                   $"Год выпуска P: {ProductionYear} г.\nГарантия: {WarrantyMonths} мес.\n" +
                       $"Хрупкий: {fragileStr}\nЦена: {Price} руб. | Кол-во: {Quant} шт.\nКачество Qp: {GetQuality:F2}";
        }
    }
}