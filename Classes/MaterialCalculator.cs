using System;
using System.Linq;

namespace MasterPaul.Classes
{
    public class MaterialCalculator
    {
        /// <summary>
        /// Метод расчета количества материала для производства продукции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="count">Количество получаемой продукции (целое)</param>
        /// <param name="param1">Параметр продукции 1 (длина/ширина) (вещественное, положительное)</param>
        /// <param name="param2">Параметр продукции 2 (вещественное, положительное)</param>
        /// <returns>Целое число - количество материала или -1 в случае ошибки</returns>
        public int CalculateMaterial(int productTypeId, int materialTypeId, int count, double param1, double param2)
        {
            if (count <= 0 || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }

            try
            {
                using (var context = new PartnerDBEntities())
                {
                    var productType = context.ProductTypes.Find(productTypeId);
                    var materialType = context.MaterialTypes.Find(materialTypeId);

                    if (productType == null || materialType == null)
                    {
                        return -1;
                    }

                    double coeff = productType.Coefficient;
                    double defectPercent = materialType.DefectPercentage;
                    double materialPerUnit = param1 * param2 * coeff;
                    double totalMaterial = materialPerUnit * count;
                    double totalWithDefect = totalMaterial * (1.0 + defectPercent);

                    return (int)Math.Ceiling(totalWithDefect);
                }
            }
            catch
            {
                return -1;
            }
        }
    }
}