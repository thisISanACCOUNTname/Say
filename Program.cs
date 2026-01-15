using System;

namespace Say
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            int number = 2132312467;
            Console.WriteLine(Say(number));
        }

        // Converts the given number into its English word translation
        static string Say(int number)
        {
            if (number == 0) return "zero";

            // Lookup arrays for single digits, teen numbers and tens multiples
            string[] ones = { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            string[] teens = { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
            string[] tens = { "", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

            // Convert numbers from 0 through 99 into words
            string SayUnder100(int n)
            {
                if (n == 0) return ""; // return empty for zero in sub-parts
                if (n < 10) return ones[n];
                if (n < 20) return teens[n - 10];
                int t = n / 10;
                int o = n % 10;
                return tens[t] + (o > 0 ? " " + ones[o] : "");
            }

            // Convert numbers from 0 through 999 into words using
            // nested SayUnder100 func for the last two digits
            string SayUnder1000(int n)
            {
                if (n == 0) return "";
                int h = n / 100;
                int rem = n % 100;
                string res = "";
                if (h > 0)
                {
                    // Add the hundreds part
                    res = ones[h] + " hundred" + (rem > 0 ? " " : "");
                }
                if (rem > 0)
                {
                    // Add the remainder (1..99)
                    res += SayUnder100(rem);
                }
                return res;
            }

            // Collect named parts (billions, millions, thousands, remainder)
            var parts = new System.Collections.Generic.List<string>();

            // Break the number into groups of three digits
            int billions = number / 1_000_000_000;
            number %= 1_000_000_000;
            int millions = number / 1_000_000;
            number %= 1_000_000;
            int thousands = number / 1_000;
            int remainder = number % 1_000;

            if (billions > 0)
            {
                parts.Add(SayUnder1000(billions) + " billion");
            }
            if (millions > 0)
            {
                parts.Add(SayUnder1000(millions) + " million");
            }
            if (thousands > 0)
            {
                parts.Add(SayUnder1000(thousands) + " thousand");
            }
            if (remainder > 0)
            {
                parts.Add(SayUnder1000(remainder));
            }

            // Join non-empty parts with spaces and trim any extra whitespace
            return string.Join(" ", parts).Trim();
        }
    }
}
