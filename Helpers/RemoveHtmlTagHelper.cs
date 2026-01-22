using System.Text.RegularExpressions;

namespace Fitness_Info.Helpers
{
    public class RemoveHtmlTagHelper
    {
        public static string RemoveHtmlTags(String input)
        {
            return Regex.Replace(input, "<.*?> | &.*?", String.Empty);
        }
    }
}
