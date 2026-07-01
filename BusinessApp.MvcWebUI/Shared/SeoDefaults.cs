using System.Collections.Generic;
using System.Linq;
using BusinessApp.CarpetWash.MvcWebUI.Models;

namespace BusinessApp.CarpetWash.MvcWebUI.Shared
{
    public static class SeoDefaults
    {
        public static IReadOnlyList<ServiceSeoPage> Services { get; } = new List<ServiceSeoPage>
        {
            new ServiceSeoPage
            {
                Slug = "hali-yikama",
                Title = "Halı Yıkama",
                SeoTitle = "Beylikdüzü Halı Yıkama | Gürpak Halı Yıkama",
                Description = "Beylikdüzü halı yıkama hizmetinde hijyenik, özenli ve güvenilir temizlik. Ücretsiz bilgi ve hızlı randevu için Gürpak Halı Yıkama ile iletişime geçin.",
                Image = "hali-yikama.png",
                Intro = "Gürpak Halı Yıkama, Beylikdüzü halı yıkama ihtiyaçlarınız için halı türüne uygun ekipman ve kontrollü temizlik süreciyle hizmet verir.",
                Detail = "Halınız teslim alındıktan sonra ön kontrol, toz alma, uygun yıkama, durulama, sıkma, kurutma ve son kontrol aşamalarından geçirilir. Amaç yalnızca görünür kiri temizlemek değil, evinizde güvenle kullanabileceğiniz ferah bir sonuç sunmaktır.",
                Advantages = new List<string> { "Beylikdüzü bölgesine odaklı hızlı servis", "Halı türüne göre uygun temizlik yaklaşımı", "Teslim öncesi son kontrol", "Telefon ve WhatsApp üzerinden kolay randevu" },
                ProcessSteps = new List<string> { "Halılarınız adresinizden teslim alınır.", "Leke ve doku kontrolü yapılarak uygun işlem belirlenir.", "Yıkama, durulama ve kurutma süreci tamamlanır.", "Son kontrol sonrası teslimat planlanır." },
                Faqs = new List<FaqItem>
                {
                    new FaqItem { Question = "Beylikdüzü'nde halı teslim alıyor musunuz?", Answer = "Evet, Beylikdüzü ve çevresinde randevuya göre teslim alma ve teslimat planlanır." },
                    new FaqItem { Question = "Halı yıkama süresi ne kadar?", Answer = "Yoğunluğa, hava koşullarına ve halı türüne göre değişir; randevu sırasında net bilgi verilir." }
                }
            },
            new ServiceSeoPage
            {
                Slug = "koltuk-yikama",
                Title = "Koltuk Yıkama",
                SeoTitle = "Beylikdüzü Koltuk Yıkama | Gürpak Halı Yıkama",
                Description = "Beylikdüzü koltuk yıkama ve yerinde koltuk temizliği için profesyonel, güven veren ve pratik çözüm. Randevu için Gürpak'a ulaşın.",
                Image = "koltuk-yikama.png",
                Intro = "Beylikdüzü koltuk yıkama hizmetimiz, koltuk kumaşına uygun yöntemlerle yerinde temizlik ve ferah bir kullanım deneyimi sunmaya odaklanır.",
                Detail = "Koltuk yüzeyinde biriken toz, günlük kullanım izleri ve lekeler için kumaş yapısı dikkate alınarak işlem yapılır. Uygulama öncesinde alan kontrol edilir, işlem sonrası koltukların havalandırılması konusunda bilgi verilir.",
                Advantages = new List<string> { "Yerinde koltuk yıkama kolaylığı", "Kumaş yapısına dikkat eden uygulama", "Beylikdüzü içinde hızlı randevu planlama", "Açık ve kolay iletişim" },
                ProcessSteps = new List<string> { "Randevu ve adres bilgisi alınır.", "Koltuk kumaşı ve kullanım durumu kontrol edilir.", "Uygun ekipmanla temizlik yapılır.", "Kullanım ve kuruma süreci için bilgilendirme yapılır." },
                Faqs = new List<FaqItem>
                {
                    new FaqItem { Question = "Koltuk yıkama evde mi yapılıyor?", Answer = "Evet, koltuk yıkama hizmeti yerinde uygulanacak şekilde planlanır." },
                    new FaqItem { Question = "Koltuklar ne zaman kullanılabilir?", Answer = "Kuruma süresi kumaş yapısına ve ortam havalandırmasına göre değişir; işlem sonrası bilgi verilir." }
                }
            },
            new ServiceSeoPage
            {
                Slug = "stor-perde-yikama",
                Title = "Stor Perde Yıkama",
                SeoTitle = "Beylikdüzü Stor Perde Yıkama | Gürpak Halı Yıkama",
                Description = "Beylikdüzü stor perde yıkama hizmetiyle perdeleriniz için özenli, düzenli ve güvenilir temizlik süreci. Gürpak'tan hızlı bilgi alın.",
                Image = "stor-perde-yikama.png",
                Intro = "Stor perde yıkama hizmetimizde perde mekanizması ve kumaş yapısı dikkate alınarak temiz, düzenli ve güven veren bir süreç hedeflenir.",
                Detail = "Stor perdeler söküm, uygun temizlik, durulama, kurutma ve teslim aşamalarıyla ele alınır. Amaç mekanizmaya zarar vermeden daha ferah ve hijyenik bir kullanım sağlamaktır.",
                Advantages = new List<string> { "Stor perde kumaşına uygun işlem", "Söküm ve teslim sürecinde planlı ilerleme", "Beylikdüzü odaklı servis", "Net randevu ve iletişim" },
                ProcessSteps = new List<string> { "Perde ölçüsü ve durumu hakkında bilgi alınır.", "Teslim alma veya uygulama süreci planlanır.", "Uygun yıkama ve kurutma işlemi yapılır.", "Teslimat öncesi kontrol edilir." },
                Faqs = new List<FaqItem>
                {
                    new FaqItem { Question = "Stor perde yıkamada mekanizma zarar görür mü?", Answer = "İşlem planlanırken perde ve mekanizma durumu kontrol edilir; uygun yöntem tercih edilir." },
                    new FaqItem { Question = "Beylikdüzü dışına hizmet var mı?", Answer = "Öncelikli hizmet bölgesi Beylikdüzü'dür; yakın bölgeler için telefonla bilgi alabilirsiniz." }
                }
            },
            new ServiceSeoPage
            {
                Slug = "yorgan-yikama",
                Title = "Yorgan Yıkama",
                SeoTitle = "Beylikdüzü Yorgan Yıkama | Gürpak Halı Yıkama",
                Description = "Beylikdüzü yorgan yıkama hizmetinde hijyenik, ferah ve özenli temizlik. Yorgan ve battaniye yıkama için Gürpak ile iletişime geçin.",
                Image = "yorgan-yikama.png",
                Intro = "Yorgan yıkama hizmetimiz, hacimli ev tekstili ürünlerinde temizlik ve ferahlık arayan Beylikdüzü müşterileri için pratik bir çözüm sunar.",
                Detail = "Yorgan türüne göre temizlik süreci planlanır; yıkama, durulama ve kurutma aşamaları düzenli şekilde tamamlanır. Teslim öncesinde ürünler kontrol edilir.",
                Advantages = new List<string> { "Yorgan ve battaniye için uygun süreç", "Hijyen ve ferahlık odaklı temizlik", "Kolay randevu ve teslimat planlama", "Beylikdüzü bölgesinde yerel hizmet" },
                ProcessSteps = new List<string> { "Ürün türü ve adet bilgisi alınır.", "Teslim alma zamanı planlanır.", "Yıkama ve kurutma işlemi tamamlanır.", "Kontrol sonrası teslim edilir." },
                Faqs = new List<FaqItem>
                {
                    new FaqItem { Question = "Yorgan ve battaniye birlikte verilebilir mi?", Answer = "Evet, ürün türleri ve adetleri randevu sırasında birlikte planlanabilir." },
                    new FaqItem { Question = "Teslimat süresi neye göre değişir?", Answer = "Ürün yoğunluğu, kurutma şartları ve servis planına göre değişir." }
                }
            }
        };

        public static ServiceSeoPage FindService(string slug)
        {
            return Services.FirstOrDefault(service => service.Slug == slug);
        }
    }
}
