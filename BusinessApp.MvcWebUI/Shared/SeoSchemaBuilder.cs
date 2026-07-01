using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using BusinessApp.CarpetWash.Entities.Concrete;
using BusinessApp.CarpetWash.MvcWebUI.Models;

namespace BusinessApp.CarpetWash.MvcWebUI.Shared
{
    public static class SeoSchemaBuilder
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };

        public static string LocalBusiness(SiteOptions site)
        {
            return Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "LocalBusiness",
                ["name"] = site.BrandName,
                ["url"] = site.BuildUrl("/"),
                ["telephone"] = site.Phone,
                ["email"] = site.Email,
                ["image"] = site.BuildUrl("/assets/img/favicon.png"),
                ["address"] = new Dictionary<string, object>
                {
                    ["@type"] = "PostalAddress",
                    ["streetAddress"] = site.Address,
                    ["addressLocality"] = site.District,
                    ["addressRegion"] = site.City,
                    ["addressCountry"] = "TR"
                },
                ["areaServed"] = new Dictionary<string, object>
                {
                    ["@type"] = "City",
                    ["name"] = $"{site.District}, {site.City}"
                },
                ["priceRange"] = "$$"
            });
        }

        public static string Breadcrumb(SiteOptions site, params (string Name, string Path)[] items)
        {
            return Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = items.Select((item, index) => new Dictionary<string, object>
                {
                    ["@type"] = "ListItem",
                    ["position"] = index + 1,
                    ["name"] = item.Name,
                    ["item"] = site.BuildUrl(item.Path)
                }).ToList()
            });
        }

        public static string Service(SiteOptions site, ServiceSeoPage service)
        {
            return Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Service",
                ["name"] = service.Title,
                ["description"] = service.Description,
                ["provider"] = new Dictionary<string, object>
                {
                    ["@type"] = "LocalBusiness",
                    ["name"] = site.BrandName,
                    ["telephone"] = site.Phone,
                    ["url"] = site.BuildUrl("/")
                },
                ["areaServed"] = $"{site.District}, {site.City}",
                ["url"] = site.BuildUrl($"/hizmetler/{service.Slug}")
            });
        }

        public static string Service(SiteOptions site, Content content)
        {
            return Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Service",
                ["name"] = content.Title,
                ["description"] = StripHtml(content.Excerpt),
                ["provider"] = new Dictionary<string, object>
                {
                    ["@type"] = "LocalBusiness",
                    ["name"] = site.BrandName,
                    ["telephone"] = site.Phone,
                    ["url"] = site.BuildUrl("/")
                },
                ["areaServed"] = $"{site.District}, {site.City}",
                ["url"] = site.BuildUrl($"/hizmetler/{content.Slug}")
            });
        }

        public static string Article(SiteOptions site, Content content, string path)
        {
            return Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Article",
                ["headline"] = content.Title,
                ["description"] = StripHtml(content.Excerpt),
                ["image"] = site.BuildUrl($"/images/content/{content.Image}"),
                ["datePublished"] = content.CreatedAt.ToString("O"),
                ["dateModified"] = content.UpdatedAt.ToString("O"),
                ["author"] = new Dictionary<string, object>
                {
                    ["@type"] = "Person",
                    ["name"] = content.User?.UserName ?? site.BrandName
                },
                ["publisher"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = site.BrandName,
                    ["logo"] = new Dictionary<string, object>
                    {
                        ["@type"] = "ImageObject",
                        ["url"] = site.BuildUrl("/assets/img/favicon.png")
                    }
                },
                ["mainEntityOfPage"] = site.BuildUrl(path)
            });
        }

        public static string StripHtml(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return Regex.Replace(value, "<.*?>", string.Empty).Trim();
        }

        private static string Serialize(object value)
        {
            return JsonSerializer.Serialize(value, JsonOptions);
        }
    }
}
