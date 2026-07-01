using System.Collections.Generic;

namespace BusinessApp.CarpetWash.MvcWebUI.Models
{
    public class SeoMetadata
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CanonicalPath { get; set; }
        public string CanonicalUrl { get; set; }
        public string ImageUrl { get; set; }
        public string Type { get; set; } = "website";
        public string Robots { get; set; } = "index, follow";
        public List<string> JsonLd { get; } = new List<string>();
    }
}
