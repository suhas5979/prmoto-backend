using Newtonsoft.Json;
using PaynowAPI.Objects.Request.Whatsapp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace PaynowAPI.Objects.Response.Campaign
{
    public class GetContactsCampaignResponse
    {
        public string id { get; set; }
        public string contact_number { get; set; }
        public string status { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string gender { get; set; }
        public List<string> tags { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string last_conversation { get; set; }
        public string unread_count { get; set; }
    }

    public class GetContactsCampaignSPResponse
    {
        [Key]
        public string id { get; set; }
        public string contact_number { get; set; }
        public string status { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string gender { get; set; }
        public string tags { get; set; }
        public string label { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string last_conversation { get; set; }
        public string unread_count { get; set; }
        public string assigned_user { get; set; }

        public GetContactsCampaignItem ToContactResponse()
        {
            return new GetContactsCampaignItem
            {
                id = this.id,
                contact_email = this.contact_email,
                contact_number = this.contact_number,
                contact_name = restoreemoji(this.contact_name) ,
                gender = this.gender,
                label = JsonConvert.DeserializeObject<ChatLabelEntity>(this.label),
                indate = this.indate,
                last_conversation = restoreemoji(this.last_conversation) ,
                tags = JsonConvert.DeserializeObject < List<string>> (this.tags),
                status = this.status,
                unread_count = this.unread_count,
                update = this.update,
                assigned_user = this.assigned_user,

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
            var sb = new StringBuilder();
            if (input == null)
            {
                input = "";
            }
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

    public class GetContactsCampaignItem
    {
        public string id { get; set; }
        public string contact_number { get; set; }
        public string status { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string gender { get; set; }
        public List<string> tags { get; set; }
        public ChatLabelEntity label { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string last_conversation { get; set; }
        public string unread_count { get; set; }
        public string assigned_user { get; set; }
    }
}
