using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;

namespace CmOutReachPortal.MVC
{
    public static class StringExtentionMethods
    {
        public static string FirstLetterToUpper(this string str)
        {
            return char.ToUpper(str[0]) + str.Substring(1);
        }
        public static string ToTitleCase(this string str)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }
    }
}
