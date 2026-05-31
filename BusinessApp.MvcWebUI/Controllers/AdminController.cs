using BusinessApp.CarpetWash.Business.Abstract;
using BusinessApp.CarpetWash.Entities.Concrete.Enums;
using BusinessApp.CarpetWash.MvcWebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessApp.CarpetWash.MvcWebUI.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly IBannerService _bannerService;
        private readonly ICategoryService _categoryService;
        private readonly ICommentService _commentService;
        private readonly IContentService _contentService;
        private readonly IFeatureService _featureService;
        private readonly ITagService _tagService;

        public AdminController(
            IBannerService bannerService,
            ICategoryService categoryService,
            ICommentService commentService,
            IContentService contentService,
            IFeatureService featureService,
            ITagService tagService)
        {
            _bannerService = bannerService;
            _categoryService = categoryService;
            _commentService = commentService;
            _contentService = contentService;
            _featureService = featureService;
            _tagService = tagService;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _contentService.GetAllContentsAsync(ContentType.Service);
            var serviceRegions = await _contentService.GetAllContentsAsync(ContentType.ServiceRegion);
            var posts = await _contentService.GetAllContentsAsync(ContentType.Post);
            var banners = await _bannerService.GetAllBannersAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var tags = await _tagService.GetAllTagsAsync();
            var features = await _featureService.GetAllFeaturesAsync();
            var comments = await _commentService.GetAllCommentsAsync();

            var model = new AdminDashboardViewModel
            {
                ServiceCount = services.Count,
                ServiceRegionCount = serviceRegions.Count,
                PostCount = posts.Count,
                BannerCount = banners.Count,
                CategoryCount = categories.Count,
                TagCount = tags.Count,
                FeatureCount = features.Count,
                CommentCount = comments.Count,
                RecentContents = services.Concat(serviceRegions).Concat(posts).OrderByDescending(x => x.UpdatedAt).Take(6),
                ActiveBanners = banners.Where(x => x.IsActive).OrderByDescending(x => x.UpdatedAt).Take(4)
            };

            return View(model);
        }
    }
}
