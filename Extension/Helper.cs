using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extension
{
    public static class Helper
    {
        public static bool isOdd(this int n)
        {
            return n % 2 != 0;
        }
        public static bool isEven(this int n)
        {
            return n % 2 == 0;
        }
        public static bool HasDigit(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return false;
            }
            foreach (char c in str)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool ChechPassword(this string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                return false;
            }
            bool hasUppewr = false;
            bool hasLower = false;
            bool hasDigit = false;
            foreach(char c in password)
            {
                if (char.IsUpper(c)) { hasUppewr = true; }
                if (char.IsLower(c)) { hasLower = true; }
                if (char.IsDigit(c)) { hasDigit = true; }
            }
            return hasUppewr && hasLower && hasDigit; 
        }
        public static string Capitalize(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return str;
            }
            return char.ToUpper(str[0]) + str.Substring(1).ToLower();
        }

        public static string CustomSubstring(this string str , int startIndex)
        {
            if (string.IsNullOrEmpty(str) || startIndex < 0 || startIndex >= str.Length)
            {
                return null;
            }
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = startIndex; i < str.Length; i++)
            {
                stringBuilder.Append(str[i]);
            }
            return stringBuilder.ToString();
        }

        public static string CustomSubstring(this string str, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(str) || startIndex < 0 || length < 0 || startIndex + length > str.Length)
            {
                return null;
            }

            StringBuilder sb = new StringBuilder(length);
            for (int i = startIndex; i < startIndex + length; i++)
            {
                sb.Append(str[i]);
            }

            return sb.ToString();
        }

        public static bool CustomContains(this string str, string value)
        {
            if (string.IsNullOrEmpty(str) || string.IsNullOrEmpty(value))
            {
                return false;
            }
            for(int i = 0; i <= str.Length - value.Length; i++)
            {
                if (str[i..(i + value.Length)] == value)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CustomContains(this string str, char c)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }
            foreach(char ch in str)
            {
                if (ch == c)
                {
                    return true;
                }

            }
            return false;
        }

    }
}
