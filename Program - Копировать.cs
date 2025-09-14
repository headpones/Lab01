using System;

namespace Lab01
{
    class Subscriber
    {
        public string FullName;
        public string PhoneNumber;
        public string Address;
        public string TariffPlan;
        public int MinutesUsed;
        public int InternetUsedMb;
        public decimal MonthlyFee;
        public DateTime ConnectionDate;
        public decimal CostPerMinute()
        {
            if (MinutesUsed == 0) return 0;
            return MonthlyFee / MinutesUsed;
        }
    }
}
