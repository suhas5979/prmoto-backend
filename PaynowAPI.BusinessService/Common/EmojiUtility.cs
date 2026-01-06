using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PaynowAPI.BusinessService.Common
{
    public class EmojiUtility
    {

        private static readonly Regex EmojiRegex = new Regex(
            @"[\uD800-\uDBFF][\uDC00-\uDFFF]|[\u2600-\u27BF]|[\u1F300-\u1F6FF]|[\u1F900-\u1F9FF]|[\u1F1E6-\u1F1FF]",
            RegexOptions.Compiled);

        public List<string> getEmojis()
        {
            string json  = @"";
            return new List<string>();
        }

        public static T RemoveEmojisFromObject<T>(T input)
        {
            var json = JsonSerializer.Serialize(input);

            var cleanedJson = EmojiRegex.Replace(json, string.Empty);

            return JsonSerializer.Deserialize<T>(cleanedJson);
        }

        public string replaceemoji(string input)
        {
            if (input == null)
            {
                input = "";
            }
            var sb = new StringBuilder();
            var enumerator = StringInfo.GetTextElementEnumerator(input);
            while (enumerator.MoveNext())
            {
                string element = enumerator.GetTextElement();
                if (isemoji(element))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(element);
                    string base64 = Convert.ToBase64String(bytes);
                    sb.Append($"[Emoji:{base64}]");
                }
                else
                {
                    sb.Append(element);
                }
            }
            return sb.ToString();

        }

        public string restoreemoji(string text)
        {
            if (text == null)
            {
                text = "";
            }
            string input = text;
            var sb = new StringBuilder();

            int i = 0;
            while (i < input.Length)
            {
                if (input.Substring(i).StartsWith("[Emoji:"))
                {
                    int end = input.IndexOf("]", i);
                    if (end > i)
                    {
                        string base64 = input.Substring(i + 7, end - (i + 7));
                        byte[] emo = Convert.FromBase64String(base64);
                        string emoji = Encoding.UTF8.GetString(emo);
                        sb.Append(emoji);
                        i = end + 1;
                        continue;
                    }
                }
                sb.Append(input[i]);
                i++;
            }
            return sb.ToString();
        }

        public bool isemoji(string input)
        {
            foreach (var a in input.EnumerateRunes())
            {
                int unicode = a.Value;
                if ((unicode >= 0x1F600 && unicode <= 0x1F64F) ||
                  (unicode >= 0x1F300 && unicode <= 0x1F5FF) ||
                  (unicode >= 0x1F680 && unicode <= 0x1F6FF) ||
                  (unicode >= 0x1F900 && unicode <= 0x1F9FF) ||
                  (unicode >= 0x1FA00 && unicode <= 0x1FA6F) ||
                  (unicode >= 0x2700 && unicode <= 0x27BF) ||
                  (unicode >= 0x2600 && unicode <= 0x27BF) ||
                  (unicode >= 0x1FA70 && unicode <= 0x1FAFF) ||
                  (unicode >= 0x1F1E6 && unicode <= 0x1F1FF) ||
                  (unicode >= 0x1FE00 && unicode <= 0xFE0F) ||
                  (unicode == 0x200D) ||
                  (unicode >= 0x1F300 && unicode <= 0x1F5FF) ||
                  (unicode >= 0x1F700 && unicode <= 0x1F77F) ||
                  (unicode >= 0x1F780 && unicode <= 0x1F7FF) ||
                  (unicode >= 0x1F800 && unicode <= 0x1F9FF) ||
                  (unicode >= 0x1F3FB && unicode <= 0x1F3FF) ||
                  (unicode >= 0xE0061 && unicode <= 0xE007F) ||
                  (unicode == 0x2B1B) ||
                  (unicode == 0xFE0F) ||
                  (unicode >= 0x02B0 && unicode <= 0x02FF) ||
                  (unicode >= 0x1F9B0 && unicode <= 0x1F9B3) ||
                  (unicode >= 0x2300 && unicode <= 0x23FF) ||
                  (unicode >= 0x1F100 && unicode <= 0x1F1FF) ||
                  (unicode >= 0x2190 && unicode <= 0x21FF) ||
                  (unicode >= 0x25A0 && unicode <= 0x25FF) ||
                  (unicode >= 0x1F0A0 && unicode <= 0x1F0FF) ||
                  (unicode >= 0x1F650 && unicode <= 0x1F67F) ||
                  (unicode >= 0x1F000 && unicode <= 0x1F02F) ||
                  (unicode >= 0x2B00 && unicode <= 0x2BFF))
                {
                    return true;
                }
            }
            return false;
        }

    }
}
