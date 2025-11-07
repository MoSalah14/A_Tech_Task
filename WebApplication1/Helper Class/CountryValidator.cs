using System.Globalization;

namespace A_Tech_Task.Helper_Class
{
    public static class CountryValidator
    {
        public static bool IsValidCountryCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 2)
                return false;
            try
            {
                var region = new RegionInfo(code.ToUpper());
                return !string.IsNullOrEmpty(region.EnglishName);
            }
            catch
            {
                return false;
            }


        }
    }
}
