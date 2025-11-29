using System.Text.RegularExpressions;

namespace SafeVault.Services
{
    public static class InputSanitizer
    {
      // Sanitizes input by removing HTML tags to prevent XSS attacks.
        private static readonly Regex HtmlTagRegex = new(@"<.*?>",
            RegexOptions.Compiled | RegexOptions.Singleline);

        public static string Sanitize(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            input = input.Trim();
            System.Console.WriteLine("Sanitizing input: " + input);
            input = Regex.Replace(input, @"[\u0000-\u001F\u007F]", string.Empty);
            System.Console.WriteLine("After removing control characters: " + input);
            input = HtmlTagRegex.Replace(input, string.Empty);
            System.Console.WriteLine("After removing HTML tags: " + input);
            return input;
        }
    }
    
}