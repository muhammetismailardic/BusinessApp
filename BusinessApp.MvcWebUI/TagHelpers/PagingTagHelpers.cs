using BusinessApp.CarpetWash.Entities.Concrete.Enums;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text;

namespace BusinessApp.CarpetWash.MvcWebUI.TagHelpers
{
    [HtmlTargetElement("content-list-pager")]
    public class PagingTagHelper : TagHelper
    {
        [HtmlAttributeName("page-size")]
        public int PageSize { get; set; }

        [HtmlAttributeName("page-count")]
        public int PageCount { get; set; }

        [HtmlAttributeName("current-type")]
        public ContentType CurrentType { get; set; }

        [HtmlAttributeName("current-page")]
        public int CurrentPage { get; set; }

        [HtmlAttributeName("is-front-side-index")]
        public bool IsFrontSideIndex { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (PageCount <= 1)
            {
                output.SuppressOutput();
                return;
            }

            output.TagName = "nav";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "blog-pagination");
            output.Attributes.SetAttribute("aria-label", "Sayfalar");

            var stringBuilder = new StringBuilder();
            stringBuilder.Append("<ul class=\"pagination justify-content-center\">");

            AppendPageItem(stringBuilder, CurrentPage - 1, CurrentPage <= 1, false, "<i class=\"bi bi-chevron-left\"></i>");

            for (int i = 1; i <= PageCount; i++)
            {
                AppendPageItem(stringBuilder, i, false, i == CurrentPage, i.ToString());
            }

            AppendPageItem(stringBuilder, CurrentPage + 1, CurrentPage >= PageCount, false, "<i class=\"bi bi-chevron-right\"></i>");
            stringBuilder.Append("</ul>");

            output.Content.SetHtmlContent(stringBuilder.ToString());
        }

        private void AppendPageItem(StringBuilder stringBuilder, int page, bool isDisabled, bool isActive, string label)
        {
            var itemClasses = new StringBuilder("page-item");
            if (isDisabled)
            {
                itemClasses.Append(" disabled");
            }

            if (isActive)
            {
                itemClasses.Append(" active");
            }

            var href = isDisabled ? "#" : GetPageHref(page);

            var ariaCurrent = isActive ? " aria-current=\"page\"" : string.Empty;
            stringBuilder.Append($"<li class=\"{itemClasses}\"><a class=\"page-link\" href=\"{href}\"{ariaCurrent}>{label}</a></li>");
        }

        private string GetPageHref(int page)
        {
            if (!IsFrontSideIndex)
            {
                return $"/Content/Index/?type={CurrentType}&IsFrontSideIndex=false&page={page}";
            }

            var path = CurrentType switch
            {
                ContentType.Service => "/hizmetler",
                ContentType.ServiceRegion => "/hizmet-bolgeleri",
                ContentType.Post => "/blog",
                _ => "/"
            };

            return page <= 1 ? path : $"{path}?page={page}";
        }
    }
}
