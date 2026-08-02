using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Heros
{
    public class PassiveSkillCardsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Name { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<int> Levels { get; set; }
        [BindProperty(SupportsGet = true)]
        public AttributeType? Attribute { get; set; }
        [BindProperty(SupportsGet = true)]
        public AdditionalType? AdditionalType { get; set; }

        public List<int> CardLevels { get; private set; }
        public List<SelectListItem> Attributes { get; private set; }
        public List<SelectListItem> AdditionalTypes { get; private set; }
        public List<PassiveSkillCard> PassiveSkillCards { get; private set; } = new List<PassiveSkillCard>();
        private readonly AppSettings appSettings;

        public PassiveSkillCardsModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGetAsync()
        {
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

            AdditionalTypes = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false)
            };
            foreach (var value in Enum.GetValues(typeof(AdditionalType)))
                AdditionalTypes.Add(new SelectListItem(text: Enum.GetName(typeof(AdditionalType), value), value: value.ToString(), selected: false));
            if (AdditionalType == null || AdditionalType < 0)
                AdditionalTypes.First().Selected = true;
            else
                AdditionalTypes.First(attr => attr.Value == AdditionalType.ToString()).Selected = true;

            var passiveSkillCardRepository = new PassiveSkillCardRepository(appSettings.ConnectionStrings.MystinaConnection);
            var passiveSkillCards = await passiveSkillCardRepository.SelectPassiveSkillCardsAsync() as List<PassiveSkillCard>;

            CardLevels = new List<int>();
            passiveSkillCards.ForEach(passiveSkillCards =>
            {
                if (!CardLevels.Contains(passiveSkillCards.Level))
                    CardLevels.Add(passiveSkillCards.Level);
            });
            CardLevels.Sort();

            if (!string.IsNullOrEmpty(Name))
                passiveSkillCards.RemoveAll(passiveSkillCard => passiveSkillCard.Name.Contains(Name));

            if (Levels.Count <= 0)
                PassiveSkillCards = passiveSkillCards;
            else
                foreach (var level in Levels)
                    PassiveSkillCards.AddRange(passiveSkillCards.Where(passiveSkillCard => passiveSkillCard.Level == level));

            if (Attribute != null && Attribute >= 0)
                PassiveSkillCards.RemoveAll(passiveSkillCards => passiveSkillCards.Attribute != Attribute);

            if (AdditionalType != null && AdditionalType >= 0)
                PassiveSkillCards.RemoveAll(passiveSkillCards => passiveSkillCards.AdditionalType != AdditionalType);

            if (PassiveSkillCards.Count == 0)
                ModelState.AddModelError("Warning", "查無搜尋條件之被動技能卡");
            else
                PassiveSkillCards = PassiveSkillCards
                    .OrderByDescending(skillCard => skillCard.Level)
                    .ThenBy(skillCard => skillCard.Attribute)
                    .ThenBy(skillCard => skillCard.AdditionalType)
                    .ThenBy(skillCard => skillCard.NormalValue)
                    .ThenBy(skillCard => skillCard.SpecialValue).ToList();
        }
    }
}
