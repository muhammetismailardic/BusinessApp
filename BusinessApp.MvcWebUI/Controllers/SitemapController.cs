using BusinessApp.CarpetWash.Business.Abstract;
using BusinessApp.CarpetWash.Entities.Concrete.Enums;
using BusinessApp.CarpetWash.MvcWebUI.Models;
using BusinessApp.CarpetWash.MvcWebUI.Shared;
using BusinessApp.MvcWebUI.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessApp.MvcWebUI.Controllers
{
    public class SitemapController : Controller
    {
        private readonly IContentService _contentService;
        private readonly SiteOptions _siteOptions;

        public SitemapController(IContentService contentService, IOptions<SiteOptions> siteOptions)
        {
            _contentService = contentService;
            _siteOptions = siteOptions.Value;
        }

        [Route("sitemap")]
        [Route("sitemap.xml")]
        public async Task<ActionResult> SitemapAsync()
        {
            var siteMapBuilder = new SitemapBuilder();
            var now = DateTime.UtcNow;

            Add(siteMapBuilder, "/", now, ChangeFrequency.Weekly, 1.0);
            Add(siteMapBuilder, "/hizmetler", now, ChangeFrequency.Weekly, 0.9);
            Add(siteMapBuilder, "/blog", now, ChangeFrequency.Weekly, 0.8);
            Add(siteMapBuilder, "/hakkimizda", now, ChangeFrequency.Monthly, 0.7);
            Add(siteMapBuilder, "/iletisim", now, ChangeFrequency.Monthly, 0.8);
            Add(siteMapBuilder, "/gizlilik-politikasi", now, ChangeFrequency.Yearly, 0.3);
            Add(siteMapBuilder, "/kvkk", now, ChangeFrequency.Yearly, 0.3);

            foreach (var service in SeoDefaults.Services)
            {
                Add(siteMapBuilder, $"/hizmetler/{service.Slug}", now, ChangeFrequency.Weekly, 0.9);
            }

            var contents = await _contentService.GetAllContentsAsync(ContentType.All);
            foreach (var content in contents.Where(content => content.IsActive))
            {
                var path = content.Type switch
                {
                    ContentType.Service => $"/hizmetler/{content.Slug}",
                    ContentType.Post => $"/blog/{content.Slug}",
                    ContentType.ServiceRegion => $"/hizmet-bolgeleri/{content.Slug}",
                    _ => null
                };

                if (!string.IsNullOrWhiteSpace(path))
                {
                    Add(siteMapBuilder, path, content.UpdatedAt, ChangeFrequency.Weekly, 0.8);
                }
            }

            return Content(siteMapBuilder.ToString(), "application/xml", Encoding.UTF8);
        }

        [Route("robots.txt")]
        public IActionResult Robots()
        {
            var content = new StringBuilder()
                .AppendLine("User-agent: *")
                .AppendLine("Allow: /")
                .AppendLine($"Sitemap: {_siteOptions.BuildUrl("/sitemap.xml")}")
                .ToString();

            return Content(content, "text/plain", Encoding.UTF8);
        }

        private void Add(SitemapBuilder builder, string path, DateTime modified, ChangeFrequency changeFrequency, double priority)
        {
            builder.AddUrl(_siteOptions.BuildUrl(path), modified: modified, changeFrequency: changeFrequency, priority: priority);
        }
    }
}
