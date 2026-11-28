using System.ComponentModel.DataAnnotations;

namespace ParcelTrack.Validation
{
    public class TrackingCodeAttribute : ValidationAttribute 
    {
        public TrackingCodeAttribute()
        {
            ErrorMessage = "Tracking code must look like PT-123456";
        }

        public override bool IsValid(object? value)
        {
            string code = value as string;
            if (string.IsNullOrEmpty(code))
            {
                return true;
            }
            if (code.Length != 9)
            {
                return false;
            }

            string digits = code.Substring(3);
            foreach (char each_char in digits)
            {
                if (each_char < '0' || each_char > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }

}
