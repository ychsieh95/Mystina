using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Heros
{
    public class EquipmentCardsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<int> Levels { get; set; }
        [BindProperty(SupportsGet = true)]
        public AdditionalType? AdditionalType { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? Magnification { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? ExclusiveHeroName { get; set; }

        public List<int> CardLevels { get; private set; }
        public List<SelectListItem> AdditionalTypes { get; private set; }
        public List<SelectListItem> Magnifications { get; private set; }
        public List<EquipmentCard> EquipmentCards { get; private set; } = new List<EquipmentCard>();
        private readonly AppSettings appSettings;

        public EquipmentCardsModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGetAsync()
        {
            AdditionalTypes = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false)
            };
            foreach (var value in Enum.GetValues(typeof(AdditionalType)))
                if ((AdditionalType)value != Models.AdditionalType.無)
                    AdditionalTypes.Add(new SelectListItem(text: Enum.GetName(typeof(AdditionalType), value), value: value.ToString(), selected: false));
            if (AdditionalType == null || AdditionalType < 0)
                AdditionalTypes.First().Selected = true;
            else
                AdditionalTypes.First(attr => attr.Value == AdditionalType.ToString()).Selected = true;

            Magnifications = new List<SelectListItem>()
            {
                new SelectListItem(text: "所有", value: "", selected: false),
                new SelectListItem(text: "200%", value: "200", selected: false),
                new SelectListItem(text: "250%", value: "250", selected: false)
            };
            if (Magnification == null || Magnification < 0)
                AdditionalTypes.First().Selected = true;
            else
                Magnifications.First(attr => attr.Value == Magnification.ToString()).Selected = true;

            var equipmentCardRepository = new EquipmentCardRepository(appSettings.ConnectionStrings.MystinaConnection);
            var equipmentCards = await equipmentCardRepository.SelectEquipmentCardsByNameAsync(name: Name, byKeywork: true) as List<EquipmentCard>;

            CardLevels = new List<int>();
            equipmentCards.ForEach(equipmentCard =>
            {
                if (!CardLevels.Contains(equipmentCard.Level))
                    CardLevels.Add(equipmentCard.Level);
            });
            CardLevels.Sort();

            if (!string.IsNullOrEmpty(Name))
                equipmentCards.RemoveAll(equipmentCard => equipmentCard.Name.Contains(Name));

            if (Levels.Count <= 0)
                EquipmentCards = equipmentCards;
            else
                foreach (var level in Levels)
                    EquipmentCards.AddRange(equipmentCards.Where(equipmentCard => equipmentCard.Level == level));

            if (AdditionalType != null && AdditionalType >= 0)
                EquipmentCards.RemoveAll(equipmentCard => equipmentCard.AdditionalType != AdditionalType);

            if (Magnification != null && Magnification >= 0)
                EquipmentCards.RemoveAll(equipmentCard => equipmentCard.Magnification != Magnification);

            var heroRepository = new HeroRepository(appSettings.ConnectionStrings.MystinaConnection);
            foreach (var equipmentCard in equipmentCards)
                equipmentCard.ExclusiveHero = (await heroRepository.SelectHeroByGuidAsync(guid: equipmentCard.ExclusiveHeroGuid));

            if (!string.IsNullOrEmpty(ExclusiveHeroName))
                EquipmentCards.RemoveAll(equipmentCard => equipmentCard.ExclusiveHero.Name != ExclusiveHeroName);

            if (EquipmentCards.Count == 0)
                ModelState.AddModelError("Warning", "查無搜尋條件之裝備卡");
            else
                EquipmentCards = EquipmentCards
                    .OrderByDescending(equipmentCard => equipmentCard.Level)
                    .ThenBy(equipmentCard => equipmentCard.AdditionalType)
                    .ThenByDescending(equipmentCard => equipmentCard.Value)
                    .ThenBy(equipmentCard => equipmentCard.ExclusiveHero.Quality)
                    .ThenBy(equipmentCard => equipmentCard.ExclusiveHero.Level)
                    .ThenBy(equipmentCard => equipmentCard.Name).ToList();
        }
    }
}
