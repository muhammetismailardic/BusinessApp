using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessApp.CarpetWash.Business.Abstract;
using BusinessApp.CarpetWash.Entities.Concrete;
using BusinessApp.CarpetWash.Entities.Concrete.Enums;
using BusinessApp.CarpetWash.MvcWebUI.Models;
using BusinessApp.CarpetWash.MvcWebUI.Shared;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BusinessApp.CarpetWash.MvcWebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IContentService _contetService;
        private readonly IBannerService _bannerService;
        private readonly IFeatureService _featureService;
        private readonly SiteOptions _siteOptions;

        public HomeController(IContentService contentService, IBannerService bannerService, IFeatureService featureService, IOptions<SiteOptions> siteOptions)
        {
            _contetService = contentService;
            _bannerService = bannerService;
            _featureService = featureService;
            _siteOptions = siteOptions.Value;
        }

        [ResponseCache(CacheProfileName = "Default2Days")]
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            SetSeo(
                "Beylikdüzü Halı Yıkama | Gürpak Halı Yıkama",
                "Beylikdüzü halı yıkama, koltuk yıkama, stor perde ve yorgan yıkama hizmetleri için Gürpak Halı Yıkama'dan hızlı randevu alın.",
                "/",
                SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/")));

            var contents = await _contetService.GetAllContentsAsync(ContentType.All);
            var banners = await _bannerService.GetAllBannersAsync();
            var homeFeature = await _featureService.GetByFeatureType(ContentType.HomeFeature);
            var homeFeatureExcerpt = await _featureService.GetByFeatureType(ContentType.HomeFeatureExcerpt);

            var homeFeatures = new List<Feature>();

            if (homeFeature.IsNotNull())
            {
                homeFeatures.Add(homeFeature);
            }

            if (homeFeatureExcerpt.IsNotNull())
            {
                homeFeatures.Add(homeFeatureExcerpt);
            }

            var content = new HomeViewModel
            {
                banners = banners,
                Services = contents.Where(x => x.Type == ContentType.Service),
                Posts = contents.Where(x => x.Type == ContentType.Post),
                ServiceRegion = contents.Where(x => x.Type == ContentType.ServiceRegion),
                HomeFeature = homeFeatures
            };

            return View(content);
        }

        [Route("hakkimizda")]
        public async Task<IActionResult> About(ContentType type)
        {
            type = type == ContentType.AboutFeature ? type : ContentType.AboutFeature;
            if (type == ContentType.AboutFeature)
            {
                SetSeo(
                    "Hakkımızda | Gürpak Halı Yıkama",
                    "Gürpak Halı Yıkama, Beylikdüzü ve İstanbul çevresinde halı, koltuk, stor perde ve yorgan yıkama hizmetleri sunar.",
                    "/hakkimizda",
                    SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), ("Hakkımızda", "/hakkimizda")));

                var serviceByType = await _featureService.GetByFeatureType(type);

                return View(serviceByType);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Route("iletisim")]
        public async Task<IActionResult> Contact(ContentType type)
        {

            type = type == ContentType.ContactFeature ? type : ContentType.ContactFeature;
            if (type == ContentType.ContactFeature)
            {
                SetSeo(
                    "İletişim | Beylikdüzü Halı Yıkama",
                    "Beylikdüzü halı yıkama, koltuk yıkama ve stor perde yıkama randevusu için Gürpak Halı Yıkama ile telefon, WhatsApp veya form üzerinden iletişime geçin.",
                    "/iletisim",
                    SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), ("İletişim", "/iletisim")));

                var serviceByType = await _featureService.GetByFeatureType(type);

                return View(serviceByType);
            }

            return RedirectToAction(nameof(Index));

        }

        [Route("gizlilik-politikasi")]
        public IActionResult PrivacyPolicy()
        {
            SetSeo(
                "Gizlilik Politikası | Gürpak Halı Yıkama",
                "Gürpak Halı Yıkama web sitesi gizlilik politikası ve kişisel verilerin korunmasına ilişkin bilgilendirme.",
                "/gizlilik-politikasi",
                SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), ("Gizlilik Politikası", "/gizlilik-politikasi")));

            ViewData["PageTitle"] = "Gizlilik Politikası";
            ViewData["PageBody"] = "Gürpak Halı Yıkama olarak iletişim formları, telefon ve WhatsApp talepleri üzerinden paylaştığınız bilgileri yalnızca talebinizi yanıtlamak ve hizmet sürecini planlamak amacıyla kullanırız. Kişisel bilgileriniz üçüncü kişilerle ticari amaçla paylaşılmaz.";
            return View("Legal");
        }

        [Route("kvkk")]
        public IActionResult Kvkk()
        {
            SetSeo(
                "KVKK Aydınlatma Metni | Gürpak Halı Yıkama",
                "Gürpak Halı Yıkama KVKK aydınlatma metni ve kişisel veri işleme süreçleri hakkında bilgilendirme.",
                "/kvkk",
                SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), ("KVKK", "/kvkk")));

            ViewData["PageTitle"] = "KVKK Aydınlatma Metni";
            ViewData["PageBody"] = "Paylaştığınız ad, telefon, e-posta ve mesaj bilgileri hizmet talebinizi değerlendirmek, randevu oluşturmak ve sizinle iletişim kurmak için işlenir. Kanuni haklarınız ve bilgi talepleriniz için iletişim kanallarımız üzerinden bize ulaşabilirsiniz.";
            return View("Legal");
        }

        [Route("hata/{statusCode?}")]
        public IActionResult Error(int? statusCode)
        {
            var code = statusCode ?? HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalStatusCode ?? 500;
            Response.StatusCode = code;

            var isNotFound = code == StatusCodes.Status404NotFound;
            SetSeo(
                isNotFound ? "Sayfa Bulunamadı | Gürpak Halı Yıkama" : "Bir Sorun Oluştu | Gürpak Halı Yıkama",
                isNotFound ? "Aradığınız sayfa taşınmış veya kaldırılmış olabilir. Gürpak Halı Yıkama ana sayfası, hizmetleri ve iletişim kanallarına ulaşabilirsiniz." : "İşleminiz sırasında geçici bir sorun oluştu.",
                null);
            if (ViewData["Seo"] is SeoMetadata seo)
            {
                seo.Robots = "noindex, follow";
            }

            ViewData["StatusCode"] = code;
            return View();
        }

        private void SetSeo(string title, string description, string canonicalPath, params string[] jsonLd)
        {
            var seo = new SeoMetadata
            {
                Title = title,
                Description = description,
                CanonicalPath = canonicalPath
            };

            foreach (var item in jsonLd.Where(item => !string.IsNullOrWhiteSpace(item)))
            {
                seo.JsonLd.Add(item);
            }

            ViewData["Seo"] = seo;
            ViewData["Title"] = title;
        }
    }
}
