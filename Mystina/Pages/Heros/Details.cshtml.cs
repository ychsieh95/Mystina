using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Heros
{
    public class DetailsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Guid { get; set; }

        public Hero Hero { get; private set; }
        public string HeroCoverImageUrl { get; private set; }
        public string HeroBackImageUrl { get; private set; }

        private readonly AppSettings appSettings;
        private readonly IWebHostEnvironment hostingEnvironment;

        public DetailsModel(IOptions<AppSettings> appSettings, IWebHostEnvironment hostingEnvironment) =>
            (this.appSettings, this.hostingEnvironment) = (appSettings.Value, hostingEnvironment);

        public async Task OnGetAsync()
        {
            var heroRepository = new HeroRepository(appSettings.ConnectionStrings.MystinaConnection);
            Hero = await heroRepository.SelectHeroByGuidAsync(guid: Guid);

            if (Hero == null)
                ModelState.AddModelError("Error", $"無編號為 {Guid} 之英雄資訊");
            else
            {
                var equipmentCardRepository = new EquipmentCardRepository(appSettings.ConnectionStrings.MystinaConnection);
                Hero.EquipmentCards = await equipmentCardRepository.SelectEquipmentCardsByHeroGuidAsync(guid: Hero.Guid) as List<EquipmentCard>;


                string heroQualityStr = Enum.GetName(typeof(QualityType), Hero.Quality).Trim('_');
                string absolutePath = $"{hostingEnvironment.WebRootPath}/images/heros/{heroQualityStr}";

                string heroCoverImagePath = System.IO.Directory.GetFileSystemEntries(absolutePath).ToList().FirstOrDefault(x => x.Contains($"{Hero.Name}_cover"));
                if (string.IsNullOrEmpty(heroCoverImagePath))
                    HeroCoverImageUrl = "";
                else
                {
                    heroCoverImagePath = heroCoverImagePath.Replace('\\', '/');
                    HeroCoverImageUrl = string.Format("{0}/{1}", heroQualityStr, heroCoverImagePath.Remove(0, heroCoverImagePath.LastIndexOf('/') + 1));
                }

                string heroBackImagePath = System.IO.Directory.GetFileSystemEntries(absolutePath).ToList().FirstOrDefault(x => x.Contains($"{Hero.Name}_back"));
                if (string.IsNullOrEmpty(heroBackImagePath))
                    HeroBackImageUrl = "";
                else
                {
                    heroBackImagePath = heroBackImagePath.Replace('\\', '/');
                    HeroBackImageUrl = string.Format("{0}/{1}", heroQualityStr, heroBackImagePath.Remove(0, heroBackImagePath.LastIndexOf('/') + 1));
                }
            }
        }
    }
}
