using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{

    /*
    public class CreateWhatsappTemplateRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public List<Component> components { get; set; }
    }
    */

    public class CreateWhatsappTemplateRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappTemplateV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string phoneNumberId { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappImageTemplateRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string image { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappImageTemplateV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string image { get; set; }
        public string phoneNumberId { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappVideoTemplateV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string video { get; set; }
        public string phoneNumberId { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappMediaTemplateV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string media { get; set; }
        public string mediaType { get; set; }
        public string phoneNumberId { get; set; }
        public List<object> components { get; set; }
    }

    public class CreateWhatsappDocumentTemplateV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public string document { get; set; }
        public string phoneNumberId { get; set; }
        public List<object> components { get; set; }
    }
    public class CreateWhatsappTemplateAPIRequest
    {
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public List<object> components { get; set; }
    }

    public class Button
    {
        public string type { get; set; }
        public string text { get; set; }
    }

    public class Component
    {
        public string type { get; set; }
        public string format { get; set; }
        public string text { get; set; }
        public Example example { get; set; }
        public List<Button> buttons { get; set; }
    }

    public class Example
    {
        public List<string> header_text { get; set; }
        public List<List<string>> body_text { get; set; }
    }

    public class CreateWhatsappImageTemplateExampleAPI
    {
        public List<string> header_handle { get; set; }
    }

    public class CreateWhatsappImageTemplateComponentAPI
    {
        public string type { get; set; }
        public string format { get; set; }
        public CreateWhatsappImageTemplateExampleAPI example { get; set; }
    }



}
