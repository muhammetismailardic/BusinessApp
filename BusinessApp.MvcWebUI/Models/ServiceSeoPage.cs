using System.Collections.Generic;

namespace BusinessApp.CarpetWash.MvcWebUI.Models
{
    public class ServiceSeoPage
    {
        public string Slug { get; set; }
        public string Title { get; set; }
        public string SeoTitle { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string Intro { get; set; }
        public string Detail { get; set; }
        public List<string> Advantages { get; set; } = new List<string>();
        public List<string> ProcessSteps { get; set; } = new List<string>();
        public List<FaqItem> Faqs { get; set; } = new List<FaqItem>();
    }

    public class FaqItem
    {
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
