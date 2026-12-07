using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Templates
{
    public static class SuggestionToSlug
    {
        public static string CleanToSlug(string text)
        {
            var slug=text.ToLower(new CultureInfo("tr"))
                .Replace("ı","i").Replace("ü","u").Replace("ö","o")
                .Replace("ş","s").Replace("ğ","g").Replace("ç","c");
            slug=Regex.Replace(slug, "[^a-zA-Z0-9]+","-");
            return slug.Trim('-');
        }
        public static List<string> SuggestionListSlug(string businessName)
        {
            var listSlug=new List<string>();
            var slug=CleanToSlug(businessName);
            if(string.IsNullOrWhiteSpace(slug)) return listSlug;

            listSlug.Add(slug);                 // - li
           
            listSlug.Add(slug.Replace("-","")); // iki ad ortasındaki silinsin meslea  
            var word=slug.Split("-");
            if (word.Length >= 2)
                listSlug.Add(slug.Split("-")[1]+slug.Split("-")[0]);  // yer degisme
            else
            {
                listSlug.Add(slug+"-randevu");
                listSlug.Add(slug+"-online");
            }
            return listSlug.Distinct().Take(3).ToList();
        }

    }
}