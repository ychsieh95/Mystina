using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Quests
{
    public class IndexModel : PageModel
    {

        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Location { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? StartPoint { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Conditions { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Steps { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<int>? Awards { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? OthersAward { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Remark { get; set; }


        public List<string> Locations { get; private set; }
        public List<Quest> Quests { get; private set; }

        private readonly AppSettings appSettings;

        public IndexModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGetAsync()
        {
            var questRepository = new QuestRepository(appSettings.ConnectionStrings.MystinaConnection);
            Quests = await questRepository.SelectQuestsAsync() as List<Quest>;

            foreach (Quest quest in Quests)
                if (Locations == null)
                    Locations = new List<string>() { quest.Location };
                else if (!Locations.Contains(quest.Location))
                    Locations.Add(quest.Location);

            if (!string.IsNullOrEmpty(Name))
                Quests.RemoveAll(quest => !quest.Name.Contains(Name));

            if (!string.IsNullOrEmpty(Location))
                Quests.RemoveAll(quest => !quest.Location.Contains(Location));

            if (!string.IsNullOrEmpty(StartPoint))
                Quests.RemoveAll(quest => !quest.StartPoint.Contains(StartPoint));

            if (!string.IsNullOrEmpty(Conditions))
                Quests.RemoveAll(quest => !quest.Conditions.Contains(Conditions));

            if (!string.IsNullOrEmpty(Steps))
                Quests.RemoveAll(quest => !quest.Steps.Contains(Steps));

            if (Awards.Contains(0))
                Quests.RemoveAll(quest => quest.ExperiencePoints == 0);

            if (Awards.Contains(1))
                Quests.RemoveAll(quest => quest.Fames == 0);

            if (Awards.Contains(2))
                Quests.RemoveAll(quest => quest.Coins == 0);

            if (!string.IsNullOrEmpty(OthersAward))
                Quests.RemoveAll(quest => !quest.Name.Contains(OthersAward));

            if (!string.IsNullOrEmpty(Remark))
                Quests.RemoveAll(quest => !quest.Name.Contains(Remark));
        }
    }
}
