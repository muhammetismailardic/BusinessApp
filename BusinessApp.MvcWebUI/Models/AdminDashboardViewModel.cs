using BusinessApp.CarpetWash.Entities.Concrete;
using System.Collections.Generic;

namespace BusinessApp.CarpetWash.MvcWebUI.Models
{
    public class AdminDashboardViewModel
    {
        public int ServiceCount { get; set; }
        public int ServiceRegionCount { get; set; }
        public int PostCount { get; set; }
        public int BannerCount { get; set; }
        public int CategoryCount { get; set; }
        public int TagCount { get; set; }
        public int FeatureCount { get; set; }
        public int CommentCount { get; set; }
        public IEnumerable<Content> RecentContents { get; set; }
        public IEnumerable<Banner> ActiveBanners { get; set; }
    }
}
