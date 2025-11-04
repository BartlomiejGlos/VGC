using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;

using VeryGenericSite.Models;

namespace VeryGenericSite.Controllers
{
    public class MeetTeamController : Controller
    {
        private readonly IWebHostEnvironment _env;
        public MeetTeamController(IWebHostEnvironment env)
        {
            _env = env;
        }
        public IActionResult HotWings()
        {
            return View();
        }

        public IActionResult Index()
        {
            var s = Directory.GetFiles(Path.Combine(_env.WebRootPath,"assets", "Images"), "*.jpg");

            ArticleModelEnumerated[] mos = Populate(s).ToArray();
            ArticleIntroductoryModel model = new ArticleIntroductoryModel(mos);
            string[] some = PopulateString(s, 8).ToArray();
            SubArticleShortModel mod = new SubArticleShortModel(
                new[]{ "SomeHeader", "Lorem ipsum dolor sit amet,orem ipsum dolor " +
                " sit amet," },
                some,
                new[] {
                    new SubArticleShortModel.ImgCaptions(1, "Lorem ipsium 23203940239840293842dolor"," consectetur adipiscin elit, sed do eiusmod tempor" ),
                    new SubArticleShortModel.ImgCaptions(2, "Lorem ipsium", " consectetur adipiscin elit," +
                    " sed do eiusmod tempor consectetur adipiscin elit, sed do eiusmod temporonsectetur " +
                    "adipiscin elit, sed do eiusmod tem"),
                new SubArticleShortModel.ImgCaptions(3,"Lorem Ipsum dolor sit amet9042834234234203942",
                "Lorem ipsum dolor sit amet," +
                " culpa qui officia deserunt mollit anim id est laborum."),
                new SubArticleShortModel.ImgCaptions(4, "Lorem something else",
                "someElseSomeSome"),
                new SubArticleShortModel.ImgCaptions(6, "LoremIpsum else", "make sure that the other party is bought in")});

            MeetTeamCompositeModel modelH = new MeetTeamCompositeModel
            {
                AricleIntro = model,
                SubShort = mod
            };
            ViewBag.SubShortMod = mod;

            //Console.WriteLine(mod.ImgCaption[0].ImgIndex + " ::ImgIndex");
            //Console.WriteLine(mod.ImgCaption[1].ImgIndex + " ::ImgIndex");

            //Console.WriteLine(mod.ImgPaths.Length);
            //Console.WriteLine(modelH.SubShort.Article[0]);

            string[] someOther = PopulateString(s, 3).ToArray();

            var PanoModel = new WidePanoramaImageModel(someOther, "VGC",
                new SingleImageArticleBundleModel[]
                {
                    new SingleImageArticleBundleModel("Lorem Ipsum","Lorem Ipsum dolor", "Lorem"),
                    new SingleImageArticleBundleModel("Lorem", "LoremIpsum Dolor Amet", "Ipsum", 3),
                    new SingleImageArticleBundleModel("Lorem Lorem", "Ipsum Dolor Amet",null, 2)
                },
                new SingleImageArticleBundleModel[]
                {
                    new SingleImageArticleBundleModel("Lorem Ipsum","Lorem Ipsum dolor", "Lorem"),
                    new SingleImageArticleBundleModel("Lorem", "LoremIpsum Dolor Amet", "Ipsum", 3),
                    new SingleImageArticleBundleModel("Lorem Lorem", "Ipsum Dolor Amet",null, 2)
                }
                );

            ViewBag.PanoModel = PanoModel;
            return View(modelH);
        }
        private IEnumerable<ArticleModelEnumerated> Populate(string[] a)
        {
            foreach (var i in a)
            {
                string k = i.Replace(Path.Combine(_env.ContentRootPath,"wwwroot"), "..");
                yield return new ArticleModelEnumerated(k,
                    new string[]
                                {
                                        "Header", "Subheader"," Lorem ipsum dolor sit amet," +
                                         " consectetur adipiscin elit, sed do eiusmod tempor"+
                                        " incididunt ut labore t dolore magna aliqua. Ut enim" +
                                        " ad minim veniam, quisnostrud exercitation ullamco" +
                                        " laboris nisi ut aliquip ex ea commodo consequat." +
                                        " Duis aute irure dolor in reprehenderit in voluptate" +
                                        " velit esse cillum dolore eu fugiat nulla pariatur." +
                                        " Excepteur sint occaecat cupidatat non proident," +
                                        " sunt in culpa qui officia deserunt mollit anim id est laborum."
                                });

            }
        } 
        private IEnumerable<string> PopulateString(string[] s, int imgAmount)
        {

            string[] copy = new string[imgAmount];
            Array.Copy(s, copy, imgAmount);
            foreach (var i in copy)
            {
                yield return i.Replace(Path.Combine(_env.ContentRootPath, "wwwroot"), "..");
            }
        }
    }
}


















