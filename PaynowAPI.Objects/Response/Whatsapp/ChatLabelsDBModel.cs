using PaynowAPI.Objects.Request.Whatsapp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class ChatLabelsDBModel
    {
        // id  title       description  color    status  
        [Key]
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string color { get; set; }
        public string status { get; set; }
        public string icon { get; set; }

        public ChatLabelEntity toChatLabelEntity()
        {
            return new ChatLabelEntity
            {
                color = this.color,
                title = this.title,
                description = this.description,
                icon = this.icon,
            };
        }
    }
}
