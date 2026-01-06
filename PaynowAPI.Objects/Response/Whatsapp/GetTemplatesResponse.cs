using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetTemplatesResponse
    {
        public List<GetTemplatesApiResponseDatum> data { get; set; }
    }
    public class GetTemplatesApiResponse
    {
        public List<GetTemplatesApiResponseDatum> data { get; set; }
        public Paging paging { get; set; }
    }
    public class Button
    {
        public string type { get; set; }
        public string text { get; set; }
        public string url { get; set; }
    }

    public class Component
    {

        public string type { get; set; }
        public string format { get; set; }
        public string text { get; set; }
        public Example example { get; set; }
        public List<Button> buttons { get; set; }


        public Component encodeEmoji()
        {
            return new Component
            {
                type = this.type,
                buttons = this.buttons,
                format = this.format,
                example = this.example,
                text = replaceemoji(this.text)
            };
        }
        public Component decodeEmoji()
        {
            return new Component
            {
                type = this.type,
                buttons = this.buttons,
                format = this.format,
                example = this.example,
                text = restoreemoji(this.text)
            };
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
            string input = text;
            if (input == null)
            {
                input = "";
            }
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

    public class Cursors
    {
        public string before { get; set; }
        public string after { get; set; }
    }

    public class GetTemplatesApiResponseDatum
    {
        public string name { get; set; }
        public List<Component> components { get; set; }
        public string language { get; set; }
        public string status { get; set; }
        public string category { get; set; }
        public string id { get; set; }
        public string previous_category { get; set; }
    }

    public class Example
    {
        public List<string> header_text { get; set; }
        public List<List<string>> body_text { get; set; }
    }

    public class Paging
    {
        public Cursors cursors { get; set; }
    }
}
