using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusinessApp.CarpetWash.DataAccess.Concrete.EntityFramework;
using BusinessApp.CarpetWash.Entities.Concrete;
using BusinessApp.CarpetWash.Business.Abstract;
using BusinessApp.CarpetWash.Entities.Concrete.Enums;
using Microsoft.AspNetCore.Identity;
using BusinessApp.CarpetWash.MvcWebUI.Models;
using BusinessApp.CarpetWash.MvcWebUI.Shared;
using Microsoft.AspNetCore.Hosting;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace BusinessApp.CarpetWash.MvcWebUI.Controllers
{
    
    public class ContentsController : Controller
    {
        private readonly IContentService _contentService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly ICommentService _commentService;
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly SiteOptions _siteOptions;
        private FileExtentions _fileExtentions;

        public ContentsController(IContentService contentService, ICategoryService categoryService, UserManager<User> userManager, IWebHostEnvironment webHostEnvironment, ITagService tagService, ICommentService commentService, IOptions<SiteOptions> siteOptions)
        {
            _contentService = contentService;
            _categoryService = categoryService;
            _userManager = userManager;
            _tagService = tagService;
            _commentService = commentService;
            _webHostEnvironment = webHostEnvironment;
            _siteOptions = siteOptions.Value;
            _fileExtentions = new FileExtentions(_webHostEnvironment);
        }

        [Route("hizmetler")]
        public Task<IActionResult> Services(int page = 1)
        {
            return FrontSideIndex(
                ContentType.Service,
                page,
                "Beylikdüzü Halı Yıkama Hizmetleri",
                "Beylikdüzü halı yıkama, koltuk yıkama, stor perde yıkama ve yorgan yıkama hizmetleri için Gürpak Halı Yıkama çözümlerini inceleyin.",
                "/hizmetler");
        }

        [Route("blog")]
        public Task<IActionResult> Blog(int page = 1)
        {
            return FrontSideIndex(
                ContentType.Post,
                page,
                "Blog | Gürpak Halı Yıkama",
                "Halı yıkama, koltuk temizliği, stor perde bakımı ve Beylikdüzü temizlik hizmetleri hakkında pratik bilgiler.",
                "/blog");
        }

        [Route("hizmet-bolgeleri")]
        public Task<IActionResult> ServiceRegions(int page = 1)
        {
            return FrontSideIndex(
                ContentType.ServiceRegion,
                page,
                "Hizmet Bölgeleri | Gürpak Halı Yıkama",
                "Gürpak Halı Yıkama'nın Beylikdüzü ve İstanbul çevresindeki hizmet bölgelerini inceleyin.",
                "/hizmet-bolgeleri");
        }

        [Route("hizmetler/{slug}")]
        public async Task<IActionResult> ServiceDetails(string slug)
        {
            var content = await FindContentBySlugAsync(ContentType.Service, slug);
            if (content != null)
            {
                SetContentSeo(content, $"/hizmetler/{content.Slug}", "Hizmetler", "/hizmetler");
                return View("FrontSide/Details", content);
            }

            var fallback = SeoDefaults.FindService(slug);
            if (fallback == null)
            {
                return NotFound();
            }

            var seo = new SeoMetadata
            {
                Title = fallback.SeoTitle,
                Description = fallback.Description,
                CanonicalPath = $"/hizmetler/{fallback.Slug}",
                ImageUrl = _siteOptions.BuildUrl($"/images/content/{fallback.Image}")
            };
            seo.JsonLd.Add(SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), ("Hizmetler", "/hizmetler"), (fallback.Title, $"/hizmetler/{fallback.Slug}")));
            seo.JsonLd.Add(SeoSchemaBuilder.Service(_siteOptions, fallback));
            ViewData["Seo"] = seo;
            ViewData["Title"] = seo.Title;

            return View("FrontSide/ServiceFallback", fallback);
        }

        [Route("blog/{slug}")]
        public async Task<IActionResult> BlogDetails(string slug)
        {
            var content = await FindContentBySlugAsync(ContentType.Post, slug);
            if (content == null)
            {
                return NotFound();
            }

            SetContentSeo(content, $"/blog/{content.Slug}", "Blog", "/blog");
            return View("FrontSide/Details", content);
        }

        [Route("hizmet-bolgeleri/{slug}")]
        public async Task<IActionResult> ServiceRegionDetails(string slug)
        {
            var content = await FindContentBySlugAsync(ContentType.ServiceRegion, slug);
            if (content == null)
            {
                return NotFound();
            }

            SetContentSeo(content, $"/hizmet-bolgeleri/{content.Slug}", "Hizmet Bölgeleri", "/hizmet-bolgeleri");
            return View("FrontSide/Details", content);
        }

        // GET: Contents
        [Route("/Content/Index/")]
        public async Task<IActionResult> Index(ContentType type, bool IsFrontSideIndex = true, int page = 1)
        {
            if (!IsFrontSideIndex && !User.IsInRole("Administrator"))
            {
                return Forbid();
            }

            if (IsFrontSideIndex)
            {
                return RedirectPermanent(GetListPath(type, page));
            }

            ICollection<Content> contents;
            ViewBag.IndexName = "";
            switch (type)
            {
                case ContentType.Unknown:
                    contents = await _contentService.GetAllContentsAsync(ContentType.Unknown);
                    ViewBag.IndexName = "Unkown Content";
                    break;
                case ContentType.Service:
                    contents = await _contentService.GetAllContentsAsync(ContentType.Service);
                    ViewBag.IndexName = "Hizmetler";
                    break;
                case ContentType.ServiceRegion:
                    contents = await _contentService.GetAllContentsAsync(ContentType.ServiceRegion);
                    ViewBag.IndexName = "Hizmet Bölgeleri";
                    break;
                case ContentType.Post:
                    contents = await _contentService.GetAllContentsAsync(ContentType.Post);
                    ViewBag.IndexName = "Halı Yıkama Haberler";
                    break;
                default:
                    contents = null;
                    break;
            }

            if (IsFrontSideIndex)
            {
                return await FrontSideIndex(type, page, ViewBag.IndexName, ViewBag.IndexName, GetListPath(type, 1));
            }
            return View(contents.OrderByDescending(x => x.UpdatedAt));
        }

        // GET: Contents/Details/5
        [Route("/Content/Details/{id:int}")]
        [Route("{slug}-{id:int}")]
        public async Task<IActionResult> Details(int? id, bool IsFrontSideDetails = true)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _contentService.FindContentByIdAsync(id);
            if (content == null)
            {
                return NotFound();
            }

            if (IsFrontSideDetails)
            {
                return RedirectPermanent(GetContentPath(content));
            }

            if (!User.IsInRole("Administrator"))
            {
                return Forbid();
            }

            return View(content);
        }

        private async Task<IActionResult> FrontSideIndex(ContentType type, int page, string title, string description, string canonicalPath)
        {
            var contents = await _contentService.GetAllContentsAsync(type);
            var contentList = contents.Where(content => content.IsActive).ToList();

            if (type == ContentType.Service)
            {
                var existingSlugs = contentList.Select(content => content.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missingFallbacks = SeoDefaults.Services
                    .Where(service => !existingSlugs.Contains(service.Slug))
                    .Select(service => new Content
                    {
                        Id = 0,
                        Type = ContentType.Service,
                        Title = service.Title,
                        Slug = service.Slug,
                        Excerpt = service.Intro,
                        Image = service.Image,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Comments = new List<BusinessApp.CarpetWash.Entities.Concrete.Comment>(),
                        Tags = new List<Tag>()
                    });

                contentList.AddRange(missingFallbacks);
            }

            var pageSize = 6;
            page = Math.Max(1, page);
            var pageCount = Math.Max(1, (int)Math.Ceiling(contentList.Count / (double)pageSize));
            page = Math.Min(page, pageCount);

            var seo = new SeoMetadata
            {
                Title = title,
                Description = description,
                CanonicalPath = page > 1 ? $"{canonicalPath}?page={page}" : canonicalPath
            };
            seo.JsonLd.Add(SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), (GetListTitle(type), canonicalPath)));
            ViewData["Seo"] = seo;
            ViewData["Title"] = title;
            ViewBag.IndexName = GetListTitle(type);

            var frontSideContents = new ContentViewModel
            {
                Contents = contentList.OrderByDescending(x => x.UpdatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                PageCount = pageCount,
                PageSize = pageSize,
                CurrentPage = page,
                Type = type,
                IsFrontSideIndex = true
            };

            return View("FrontSide/Index", frontSideContents);
        }

        private async Task<Content> FindContentBySlugAsync(ContentType type, string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return null;
            }

            var contents = await _contentService.GetAllContentsAsync(type);
            return contents.FirstOrDefault(content =>
                content.IsActive &&
                string.Equals(content.Slug, slug, StringComparison.OrdinalIgnoreCase));
        }

        private void SetContentSeo(Content content, string canonicalPath, string parentName, string parentPath)
        {
            var fallbackService = content.Type == ContentType.Service ? SeoDefaults.FindService(content.Slug) : null;
            var description = fallbackService?.Description ?? SeoSchemaBuilder.StripHtml(content.Excerpt);
            if (string.IsNullOrWhiteSpace(description))
            {
                description = $"{content.Title} hakkında detaylı bilgi ve Beylikdüzü bölgesinde Gürpak Halı Yıkama hizmetleri.";
            }

            var seo = new SeoMetadata
            {
                Title = fallbackService?.SeoTitle ?? $"{content.Title} | Gürpak Halı Yıkama",
                Description = description.Length > 160 ? description.Substring(0, 157) + "..." : description,
                CanonicalPath = canonicalPath,
                ImageUrl = string.IsNullOrWhiteSpace(content.Image) ? null : _siteOptions.BuildUrl($"/images/content/{content.Image}"),
                Type = content.Type == ContentType.Post ? "article" : "website"
            };

            seo.JsonLd.Add(SeoSchemaBuilder.Breadcrumb(_siteOptions, ("Anasayfa", "/"), (parentName, parentPath), (content.Title, canonicalPath)));
            if (content.Type == ContentType.Post)
            {
                seo.JsonLd.Add(SeoSchemaBuilder.Article(_siteOptions, content, canonicalPath));
            }
            else if (content.Type == ContentType.Service)
            {
                seo.JsonLd.Add(SeoSchemaBuilder.Service(_siteOptions, content));
            }

            ViewData["Seo"] = seo;
            ViewData["Title"] = seo.Title;
        }

        private static string GetListTitle(ContentType type)
        {
            return type switch
            {
                ContentType.Service => "Hizmetler",
                ContentType.ServiceRegion => "Hizmet Bölgeleri",
                ContentType.Post => "Blog",
                _ => "İçerikler"
            };
        }

        private static string GetListPath(ContentType type, int page)
        {
            var path = type switch
            {
                ContentType.Service => "/hizmetler",
                ContentType.ServiceRegion => "/hizmet-bolgeleri",
                ContentType.Post => "/blog",
                _ => "/"
            };

            return page > 1 ? $"{path}?page={page}" : path;
        }

        private static string GetContentPath(Content content)
        {
            return content.Type switch
            {
                ContentType.Service => $"/hizmetler/{content.Slug}",
                ContentType.Post => $"/blog/{content.Slug}",
                _ => $"/{content.Slug}-{content.Id}"
            };
        }

        // GET: Contents/Create
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create(ContentType type)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            var createContent = new ContentViewModel()
            {
                UserId = user.Id,
                Type = NormalizeManagedContentType(type)
            };

            await ApplyMappedCategoryAsync(createContent);

            return View(createContent);
        }

        //POST: Contents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create([Bind("Id,UserId,CategoryId,Title,Slug,Excerpt,Text,ProfileImage,IsActive,Type")] ContentViewModel contentViewModel, string tags)
        {
            string[] tagsarray;
            await ApplyMappedCategoryAsync(contentViewModel);

            if (ModelState.IsValid)
            {
                string uniqueFileName = _fileExtentions.UploadedFile(contentViewModel.ProfileImage, "content");

                var content = new Content()
                {
                    Id = contentViewModel.Id,
                    Type = contentViewModel.Type,
                    CategoryId = contentViewModel.CategoryId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    Excerpt = contentViewModel.Excerpt,
                    Image = uniqueFileName != null ? uniqueFileName : null,
                    IsActive = contentViewModel.IsActive,
                    Text = contentViewModel.Text,
                    Title = contentViewModel.Title,
                    Slug = contentViewModel.Slug,
                    UserId = contentViewModel.UserId,
                    VisitCount = 1453
                };
                await _contentService.CreateAsync(content);

                if (!string.IsNullOrEmpty(tags))
                {
                    tagsarray = tags.Split(',');

                    for (int i = 0; i < tagsarray.Length; i++)
                    {
                        var tag = new Tag()
                        {
                            ContentId = content.Id,
                            Name = tagsarray[i]
                        };
                        await _tagService.CreateAsync(tag);
                    }
                }
                return RedirectToAction("Index", "Contents", new { type = content.Type, IsFrontSideIndex = false });
            }

            return View(contentViewModel);
        }

        //// GET: Contents/Edit/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int? id)
        {
            // TODO: This code can be more simplified by eliminating Categories Feature..

            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(HttpContext.User);
            var content = await _contentService.FindContentByIdAsync(id);
            if (content == null)
            {
                return NotFound();
            }

            string tagsAsString = string.Join(",", content.Tags.Select(x => x.Name).ToList());

            var updateContent = new ContentViewModel()
            {
                UserId = user.Id,
                Type = NormalizeManagedContentType(content.Type),
                CategoryId = content.CategoryId,
                CurrentImage = content.Image,
                Excerpt = content.Excerpt,
                Id = content.Id,
                IsActive = content.IsActive,
                Text = content.Text,
                Title = content.Title,
                Slug = content.Slug,
                CreatedAt = content.CreatedAt,
                Tags = tagsAsString
            };

            await ApplyMappedCategoryAsync(updateContent);

            return View(updateContent);
        }

        //// POST: Contents/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to, for 
        //// more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,CategoryId,Title,Slug,Excerpt,Text,ProfileImage,IsActive,Type,CurrentImage,CreatedAt")] ContentViewModel contentViewModel, string tags)
        {
            if (id != contentViewModel.Id)
            {
                return NotFound();
            }

            var existingContent = await _contentService.FindContentByIdAsync(id);
            if (existingContent == null)
            {
                return NotFound();
            }

            contentViewModel.Type = NormalizeManagedContentType(existingContent.Type);
            contentViewModel.UserId = existingContent.UserId;
            contentViewModel.CurrentImage = existingContent.Image;
            contentViewModel.CreatedAt = existingContent.CreatedAt;
            await ApplyMappedCategoryAsync(contentViewModel);

            if (ModelState.IsValid)
            {
                string uniqueFileName;
                string[] tagsarray;
                var content = new Content();
                try
                {
                    await _tagService.DeleteByContentId(id);
                    content.Id = contentViewModel.Id;
                    content.UserId = contentViewModel.UserId;
                    content.CategoryId = contentViewModel.CategoryId;
                    content.Title = contentViewModel.Title;
                    content.Slug = contentViewModel.Slug;
                    content.Excerpt = contentViewModel.Excerpt;
                    content.Text = contentViewModel.Text;
                    content.IsActive = contentViewModel.IsActive;
                    content.Type = contentViewModel.Type;
                    content.Image = contentViewModel.CurrentImage;
                    content.CreatedAt = contentViewModel.CreatedAt;
                    content.UpdatedAt = DateTime.Now;

                    if (contentViewModel.ProfileImage != null)
                    {
                        if(content.Image != null)
                        {
                            //Old Image Delete operation goes here
                            var directory = _fileExtentions._rootImageDirectory + "/content/" + content.Image;
                            _fileExtentions.DeleteFile(directory);
                        }

                        //Adding newly added image to directory.
                        uniqueFileName = _fileExtentions.UploadedFile(contentViewModel.ProfileImage, "content");
                        content.Image = uniqueFileName;
                    }
                    await _contentService.UpdateAsync(content);

                    //TODO: This can be change later.
                    if (!string.IsNullOrEmpty(tags))
                    {
                        tagsarray = tags.Split(',');
                        for (int i = 0; i < tagsarray.Length; i++)
                        {
                            var tag = new Tag()
                            {
                                ContentId = content.Id,
                                Name = tagsarray[i]
                            };
                            await _tagService.CreateAsync(tag);
                        }
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ContentExists(content.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new { type = content.Type, IsFrontSideIndex = false });
            }
            return View(contentViewModel);
        }

        //// GET: Contents/Delete/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _contentService.FindContentByIdAsync(id);
            if (content == null)
            {
                return NotFound();
            }

            return View(content);
        }

        //// POST: Contents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var content = (await _contentService.FindContentByIdAsync(id));
            if (content == null)
            {
                return NotFound();
            }

            if (content.Image != null)
            {
                //Old Image Delete operation goes here
                var directory = _fileExtentions._rootImageDirectory + "/content/" + content.Image;
                _fileExtentions.DeleteFile(directory);
            }

            await _tagService.DeleteByContentId(id);
            foreach (var comment in await _commentService.GetAllCommentsByContentIdAsync(id))
            {
                await _commentService.DeleteAsync(comment.Id);
            }
            await _contentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index), new { type = content.Type, IsFrontSideIndex = false });
        }
        private async Task<bool> ContentExists(int id)
        {
            return await _contentService.Exist(id);
        }

        private async Task<bool> ApplyMappedCategoryAsync(ContentViewModel contentViewModel)
        {
            contentViewModel.Type = NormalizeManagedContentType(contentViewModel.Type);
            contentViewModel.DisplayTypeName = GetContentTypeDisplayName(contentViewModel.Type);

            var expectedCategoryName = GetMappedCategoryName(contentViewModel.Type);
            contentViewModel.CategoryName = expectedCategoryName;

            var categories = await _categoryService.GetAllCategoriesAsync();
            var expectedCategory = categories.FirstOrDefault(category =>
                string.Equals(category.Name, expectedCategoryName, StringComparison.OrdinalIgnoreCase));

            if (expectedCategory == null)
            {
                ModelState.AddModelError(nameof(ContentViewModel.CategoryId), $"The required category '{expectedCategoryName}' does not exist.");
                return false;
            }

            contentViewModel.CategoryId = expectedCategory.Id;
            contentViewModel.CategoryName = expectedCategory.Name;
            return true;
        }

        private static ContentType NormalizeManagedContentType(ContentType type)
        {
            return type switch
            {
                ContentType.Service => ContentType.Service,
                ContentType.ServiceRegion => ContentType.ServiceRegion,
                ContentType.Post => ContentType.Post,
                _ => ContentType.Post
            };
        }

        private static string GetMappedCategoryName(ContentType type)
        {
            return NormalizeManagedContentType(type) switch
            {
                ContentType.Service => "Hizmetlerimiz",
                ContentType.ServiceRegion => "Hizmet Bölgeleri",
                _ => "Posts"
            };
        }

        private static string GetContentTypeDisplayName(ContentType type)
        {
            return NormalizeManagedContentType(type) switch
            {
                ContentType.Service => "Service",
                ContentType.ServiceRegion => "Region",
                _ => "Post"
            };
        }
    }
}
