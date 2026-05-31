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
            var isFrontSideIndex = IsFrontSideIndex.ToString().ToLowerInvariant();
            stringBuilder.Append("<ul class=\"pagination justify-content-center\">");

            AppendPageItem(stringBuilder, CurrentPage - 1, CurrentPage <= 1, false, "<i class=\"bi bi-chevron-left\"></i>", isFrontSideIndex);

            for (int i = 1; i <= PageCount; i++)
            {
                AppendPageItem(stringBuilder, i, false, i == CurrentPage, i.ToString(), isFrontSideIndex);
            }

            AppendPageItem(stringBuilder, CurrentPage + 1, CurrentPage >= PageCount, false, "<i class=\"bi bi-chevron-right\"></i>", isFrontSideIndex);
            stringBuilder.Append("</ul>");

            output.Content.SetHtmlContent(stringBuilder.ToString());
        }

        private void AppendPageItem(StringBuilder stringBuilder, int page, bool isDisabled, bool isActive, string label, string isFrontSideIndex)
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

            var href = isDisabled
                ? "#"
                : $"/Content/Index?type={CurrentType}&IsFrontSideIndex={isFrontSideIndex}&page={page}";

            var ariaCurrent = isActive ? " aria-current=\"page\"" : string.Empty;
            stringBuilder.Append($"<li class=\"{itemClasses}\"><a class=\"page-link\" href=\"{href}\"{ariaCurrent}>{label}</a></li>");
        }
    }
}
