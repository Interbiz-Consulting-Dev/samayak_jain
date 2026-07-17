using BankingApplication.Models;
using System;

namespace BankingApplication.Extensions
{
    internal static class CommonExtensions
    {   
        // String Extensions
        public static bool IsValidPAN(this string pan)
        {
            return !string.IsNullOrWhiteSpace(pan)
                   && pan.Length == 10;
        }
        public static string ToTitleCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            return System.Globalization.CultureInfo
                .CurrentCulture.TextInfo
                .ToTitleCase(text.ToLower());
        }
    }
}