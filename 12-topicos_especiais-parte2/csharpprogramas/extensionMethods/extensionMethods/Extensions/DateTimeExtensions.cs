
namespace extensionMethods.Extensions
{
    static class DateTimeExtensions
    {
        public static string? ElapsedTime(this DateTime thisObj) //this datetime thisobj é uma ref para o proprio objeto
        {
            TimeSpan duration = DateTime.Now.Subtract(thisObj);

            if (duration.TotalHours < 24)
            {
                return duration.TotalHours.ToString("F1") + " hours";
            }
            else
            {
                return duration.TotalDays.ToString("F1") + " days";
            }
        }
    }
}
