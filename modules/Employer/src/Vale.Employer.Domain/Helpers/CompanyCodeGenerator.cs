using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Vale.Employer.Helpers
{
    public class CompanyCodeGenerator
    {
        private static readonly char[] Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();
        // excludes 0/O/1/I to avoid visual confusion

        public static string Generate(string companyName)
        {
            var initials = GetInitials(companyName); // "Access Bank" -> "ACBA"
            var suffix = RandomNumberGenerator.GetString(Chars, 4); // e.g. "K7P2"
            return $"{initials}-{suffix}"; // "ACBA-K7P2"
        }

        private static string GetInitials(string name)
        {
            var cleaned = Regex.Replace(name.ToUpperInvariant(), @"[^A-Z0-9\s]", "");
            var words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                .Where(w => w != "LTD" && w != "LIMITED" && w != "PLC")
                                .ToArray();

            if (words.Length == 0) return "XXXX";
            if (words.Length == 1) return words[0].PadRight(4, 'X')[..4];

            return string.Concat(words.Take(2).Select(w => w.PadRight(2, 'X')[..2]));
        }
    }
}
