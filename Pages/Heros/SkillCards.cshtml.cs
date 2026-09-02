using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Heros
{
    public class SkillCardsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<int> Levels { get; set; }
        [BindProperty(SupportsGet = true)]
        public OccupationType? Occupation { get; set; }
        [BindProperty(SupportsGet = true)]
        public AttributeType? Attribute { get; set; }

        public List<int> CardLevels { get; private set; }
        public List<SelectListItem> Occupations { get; private set; }
        public List<SelectListItem> Attributes { get; private set; }
        public List<SkillCard> SkillCards { get; private set; } = new List<SkillCard>();
        private readonly AppSettings appSettings;

        public SkillCardsModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGetAsync()
        {
            Occupations = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false)
            };
            foreach (var value in Enum.GetValues(typeof(OccupationType)))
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

            var skillCardRepository = new SkillCardRepository(appSettings.ConnectionStrings.MystinaConnection);
            var skillCards = await skillCardRepository.SelectSkillCardsByNameAsync(name: Name, byKeywork: true) as List<SkillCard>;

            CardLevels = new List<int>();
            skillCards.ForEach(skillCard =>
            {
                if (!CardLevels.Contains(skillCard.Level))
                    CardLevels.Add(skillCard.Level);
            });
            CardLevels.Sort();

            if (!string.IsNullOrEmpty(Name))
                skillCards.RemoveAll(skillCard => skillCard.Name.Contains(Name));

            if (Levels.Count <= 0)
                SkillCards = skillCards;
            else
                foreach (var level in Levels)
                    SkillCards.AddRange(skillCards.Where(skillCard => skillCard.Level == level));

            if (Occupation != null && Occupation >= 0 && Occupation != OccupationType.全職)
                SkillCards.RemoveAll(skillCard => skillCard.Occupation != Occupation && skillCard.Occupation != OccupationType.全職);

            if (Attribute != null && Attribute >= 0)
                SkillCards.RemoveAll(skillCard => skillCard.Attribute != Attribute);

            if (SkillCards.Count == 0)
                ModelState.AddModelError("Warning", "查無搜尋條件之技能卡");
            else
                SkillCards = SkillCards
                    .OrderByDescending(skillCard => skillCard.Level)
                    .ThenBy(skillCard => skillCard.Occupation)
                    .ThenBy(skillCard => skillCard.Attribute)
                    .ThenBy(skillCard => skillCard.MainCoefficient)
                    .ThenBy(skillCard => skillCard.SecondCoefficient)
                    .ThenBy(skillCard => skillCard.NormalSpx)
                    .ThenBy(skillCard => skillCard.SpecialSpx).ToList();
        }
    }
}
