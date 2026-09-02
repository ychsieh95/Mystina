using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Heros
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int MinLevel { get; set; } = 0;
        [BindProperty(SupportsGet = true)]
        public int MaxLevel { get; set; } = 600;
        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; }
        [BindProperty(SupportsGet = true)]
        public OccupationType? Occupation { get; set; }
        [BindProperty(SupportsGet = true)]
        public AttributeType? Attribute { get; set; }
        [BindProperty(SupportsGet = true)]
        public PersonalityType? Personality { get; set; }
        [BindProperty(SupportsGet = true)]
        public QualityType? Quality { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? EquipmentCard { get; set; }

        public List<SelectListItem> Occupations { get; private set; }
        public List<SelectListItem> Attributes { get; private set; }
        public List<SelectListItem> Personalitys { get; private set; }
        public List<SelectListItem> Qualitys { get; private set; }
        public List<Hero> Heros { get; private set; }

        private readonly AppSettings appSettings;

        public IndexModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGet()
        {
            Occupations = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false)
            };
            foreach (var value in Enum.GetValues(typeof(OccupationType)))
                if ((OccupationType)value != OccupationType.全職)
                    Occupations.Add(new SelectListItem(text: Enum.GetName(typeof(OccupationType), value), value: value.ToString(), selected: false));
            if (Occupation == null || Occupation < 0)
                Occupations.First().Selected = true;
            else
                Occupations.First(attr => attr.Value == Occupation.ToString()).Selected = true;

            Attributes = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false),
            };
            foreach (var value in Enum.GetValues(typeof(AttributeType)))
                Attributes.Add(new SelectListItem(text: Enum.GetName(typeof(AttributeType), value), value: value.ToString(), selected: false));
            if (Attribute == null || Attribute < 0)
                Attributes.First().Selected = true;
            else
                Attributes.First(attr => attr.Value == Attribute.ToString()).Selected = true;

            Personalitys = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false)
            };
            foreach (var value in Enum.GetValues(typeof(PersonalityType)))
                Personalitys.Add(new SelectListItem(text: Enum.GetName(typeof(PersonalityType), value), value: value.ToString(), selected: false));
            if (Personality == null || Personality < 0)
                Personalitys.First().Selected = true;
            else
                Personalitys.First(attr => attr.Value == Personality.ToString()).Selected = true;

            Qualitys = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false),
            };
            foreach (var value in Enum.GetValues(typeof(QualityType)))
                Qualitys.Add(new SelectListItem(text: Enum.GetName(typeof(QualityType), value).Trim('_'), value: value.ToString(), selected: false));
            if (Quality == null || Quality < 0)
                Qualitys.First().Selected = true;
            else
                Qualitys.First(attr => attr.Value == Quality.ToString()).Selected = true;

            var heroRepository = new HeroRepository(appSettings.ConnectionStrings.MystinaConnection);
            if (string.IsNullOrEmpty(Name))
                Heros = await heroRepository.SelectHerosAsync() as List<Hero>;
            else
                Heros = await heroRepository.SelectHerosByNameAsync(name: Name, byKeywork: true) as List<Hero>;

            if (Occupation != null && Occupation >= 0)
                Heros.RemoveAll(hero => hero.Occupation != Occupation);

            if (Attribute != null && Attribute >= 0)
                Heros.RemoveAll(hero => hero.Attribute != Attribute);

            if (Personality != null && Personality >= 0)
                Heros.RemoveAll(hero => hero.Personality != Personality);
            
            if (Quality != null && Quality >= 0)
                Heros.RemoveAll(hero => hero.Quality != Quality);

            var equipmentCardRepository = new EquipmentCardRepository(appSettings.ConnectionStrings.MystinaConnection);
            foreach (var hero in Heros)
                hero.EquipmentCards = await equipmentCardRepository.SelectEquipmentCardsByHeroGuidAsync(guid: hero.Guid) as List<EquipmentCard>;

            if (!string.IsNullOrEmpty(EquipmentCard))
                Heros.RemoveAll(hero => !hero.EquipmentCards.Any(card => card.Name.Contains(EquipmentCard)));

            if (Heros.Count <= 0)
                ModelState.AddModelError("Warning", "查無符合條件英雄");
            else
                Heros = Heros
                .OrderBy(hero => hero.Quality)
                .ThenByDescending(hero => hero.Level)
                .ThenBy(hero => hero.Occupation)
                .ThenBy(hero => hero.Personality)
                .ThenBy(hero => hero.Attribute)
                .ThenByDescending(hero => hero.Positivity)
                .ThenBy(hero => hero.IntrinsicSkill).ToList();
        }
    }
}
