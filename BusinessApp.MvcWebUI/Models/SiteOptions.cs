using System;
using System.Linq;

namespace BusinessApp.CarpetWash.MvcWebUI.Models
{
    public class SiteOptions
    {
        public string BaseUrl { get; set; } = "https://www.gurpakhaliyikama.com";
        public string BrandName { get; set; } = "Gürpak Halı Yıkama";
        public string Phone { get; set; } = "+90 530 223 5241";
        public string WhatsAppPhone { get; set; } = "+90 530 223 5241";
        public string Email { get; set; } = "info@gurpakhaliyikama.com";
        public string Address { get; set; } = "Beylikdüzü, İstanbul";
        public string District { get; set; } = "Beylikdüzü";
        public string City { get; set; } = "İstanbul";
        public string MapEmbedUrl { get; set; } = "https://www.google.com/maps?q=Beylikd%C3%BCz%C3%BC%20%C4%B0stanbul&output=embed";
        public string GoogleVerificationCode { get; set; } = "kpHUkYzzXZxrHWkNDPdu9Anb_XIZ6ZAkPKWqnGDW1G0";

        public string BuildUrl(string path)
        {
            var baseUrl = (BaseUrl ?? string.Empty).Trim().TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = "https://www.gurpakhaliyikama.com";
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                return baseUrl + "/";
            }

            if (Uri.TryCreate(path, UriKind.Absolute, out _))
            {
                return path;
            }

            return baseUrl + "/" + path.TrimStart('/');
        }

        public string PhoneHref => NormalizePhone(Phone);
        public string WhatsAppUrl => $"https://wa.me/{NormalizePhone(WhatsAppPhone).TrimStart('+')}?text={Uri.EscapeDataString("Merhaba, Beylikdüzü halı yıkama hizmeti için bilgi almak istiyorum.")}";

        private static string NormalizePhone(string value)
        {
            return new string((value ?? string.Empty).Where(character => char.IsDigit(character) || character == '+').ToArray());
        }
    }
}
