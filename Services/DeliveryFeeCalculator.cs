using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ParcelTrack.Services
{
    public class DeliveryFeeCalculator: IDeliveryFeeCalculator
    {
        private const decimal BaseFee = 500m;
        private const decimal PerKg = 150m;
        private const decimal FarBranchExtra = 300m;

        public decimal Calculate(double weightKg, string parish)
        {
            bool in_kingston_area = (parish == "Kingston" || parish == "St Andrew");

            
            decimal whole_kg = (decimal)Math.Ceiling(weightKg);

            decimal fee = BaseFee + PerKg * whole_kg;
            if (!in_kingston_area)
            {
                fee = fee + FarBranchExtra;
            }
            return fee;
        }
    }
}
