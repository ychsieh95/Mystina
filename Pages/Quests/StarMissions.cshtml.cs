using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Mystina.Models;
using Mystina.Repositorys;

namespace Mystina.Pages.Quests
{
    public class StarMissionsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int? StarType { get; set; }

        public List<StarMission> StarMissions { get; private set; }

        private readonly AppSettings appSettings;

        public StarMissionsModel(IOptions<AppSettings> appSettings) =>
            this.appSettings = appSettings.Value;

        public async Task OnGetAsync()
        {
            var starMissionRepository = new StarMissionRepository(appSettings.ConnectionStrings.MystinaConnection);
            StarMissions = await starMissionRepository.SelectStarMissionsAsync() as List<StarMission>;

            if (StarType > 0)
                StarMissions = StarMissions
                    .FindAll(starMission => starMission.StarType[0] == char.Parse(StarType.ToString()))
                    .OrderBy(starMission => starMission.StarType).ToList();
            ;
        }
    }
}
