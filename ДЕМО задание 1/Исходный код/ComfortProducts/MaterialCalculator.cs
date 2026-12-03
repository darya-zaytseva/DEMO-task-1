using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComfortProducts
{
    public static class MaterialCalculator
    {
        public static int CalculateRawMaterialAmount(
            int productTypeId, int materialTypeId, int productCount, double param1, double param2)
        {
            if (productCount <= 0)
            {
                return -1;
            }
            if (!IsPositiveNumber(param1) || !IsPositiveNumber(param2))
            {
                return -1;
            }
            double? coefficient = ProductRepository.GetProductTypeCoefficient(productTypeId);
            double? lossPercentage = ProductRepository.GetMaterialLossPercentage(materialTypeId);
            if (coefficient == null || lossPercentage == null)
            {
                return -1;
            }
            double rawPerUnit = param1 * param2 * coefficient.Value;
            double rawWithLoss = rawPerUnit * productCount * (1 + lossPercentage.Value);
            double roundedAmount = Math.Ceiling(rawWithLoss);
            if (roundedAmount > int.MaxValue)
            {
                return -1;
            }
            return (int)roundedAmount;
        }

        private static bool IsPositiveNumber(double value)
        {
            return value > 0 && !double.IsInfinity(value);
        }
    }
}
