using System;

namespace Diplom.Services
{
    public static class ValidationHelper
    {
        public static bool IsValidString(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidDouble(string input, out double result)
        {
            return double.TryParse(input, out result) && result > 0;
        }

        public static bool IsValidInt(string input, out int result)
        {
            return int.TryParse(input, out result) && result > 0;
        }

        public static bool IsValidPrice(string input, out decimal result)
        {
            return decimal.TryParse(input, out result) && result > 0;
        }

        public static bool IsValidMaintenanceCost(string input, out decimal result)
        {
            return decimal.TryParse(input, out result) && result >= 0;
        }

        public static bool IsValidCapacity(string input, out int result)
        {
            return int.TryParse(input, out result) && result > 0 && result <= 10;
        }

        public static bool IsValidDateRange(DateTime checkIn, DateTime checkOut)
        {
            return checkOut > checkIn;
        }

        public static bool IsValidGuestCount(int guestCount, int capacity)
        {
            return guestCount > 0 && guestCount <= capacity;
        }
    }
}