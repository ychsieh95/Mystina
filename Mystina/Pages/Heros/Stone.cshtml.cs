using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mystina.Models;

namespace Mystina.Pages.Heros
{
    public class StoneModel : PageModel
    {
        [BindProperty]
        public List<Hero> Heros { get; set; } = new List<Hero>()
        {
            new Hero(),
            new Hero(),
            new Hero(),
            new Hero(),
            new Hero()
        };

        public List<List<SelectListItem>> QualitysList { get; private set; }

        public Hero Hero { get; private set; }

        public void OnGet()
        {
            QualitysList = new List<List<SelectListItem>>();
            for (int i = 0; i < 5; i++)
            {
                QualitysList.Add(new List<SelectListItem>());
                var qualitys = QualitysList.Last();

                foreach (var value in Enum.GetValues(typeof(QualityType)))
                {
                    if (int.Parse(Enum.GetName(typeof(QualityType), value).Trim('_')) > 1020)
                        continue;
                    else
                        qualitys.Add(new SelectListItem(text: Enum.GetName(typeof(QualityType), value).Trim('_'), value: value.ToString(), selected: false));
                }
                if (Heros[i].Quality < 0 || Heros[i].Quality == QualityType._1920 || Heros[i].Quality == QualityType._1820 || Heros[i].Quality == QualityType._780)
                    qualitys.First().Selected = true;
                else
                    qualitys.First(attr => (QualityType)Enum.Parse(typeof(QualityType), attr.Value) == Heros[i].Quality).Selected = true;
            }

            Hero = new Hero();
        }

        public void OnPost()
        {
            QualitysList = new List<List<SelectListItem>>();
            for (int i = 0; i < 5; i++)
            {
                QualitysList.Add(new List<SelectListItem>());
                var qualitys = QualitysList.Last();

                foreach (var value in Enum.GetValues(typeof(QualityType)))
                {
                    if (int.Parse(Enum.GetName(typeof(QualityType), value).Trim('_')) > 1020)
                        continue;
                    else
                        qualitys.Add(new SelectListItem(text: Enum.GetName(typeof(QualityType), value).Trim('_'), value: value.ToString(), selected: false));
                }
                if (Heros[i].Quality < 0 || Heros[i].Quality == QualityType._1920 || Heros[i].Quality == QualityType._1820 || Heros[i].Quality == QualityType._780)
                    qualitys.First().Selected = true;
                else
                    qualitys.First(attr => (QualityType)Enum.Parse(typeof(QualityType), attr.Value) == Heros[i].Quality).Selected = true;
            }

            var values = new List<decimal>();
            foreach (var hero in Heros)
            {
                var valueList = new List<decimal>()
                {
                    hero.STR,
                    hero.INT,
                    hero.VIT,
                    hero.DEX,
                    hero.LUK,
                    hero.ATK,
                    hero.DEF,
                    hero.HIT,
                    hero.AGI,
                    hero.HPX,
                    hero.SPX
                };

                switch (hero.Quality)
                {
                    case QualityType._1020:
                        for (int i = 0; i < valueList.Count; i++)
                            valueList[i] *= 0.03m;
                        break;
                    case QualityType._950:
                        for (int i = 0; i < valueList.Count; i++)
                            valueList[i] *= 0.028m;
                        break;
                    case QualityType._870:
                        for (int i = 0; i < valueList.Count; i++)
                            valueList[i] *= 0.026m;
                        break;
                    case QualityType._770:
                        for (int i = 0; i < valueList.Count; i++)
                            valueList[i] *= 0.024m;
                        break;
                    case QualityType._750:
                        for (int i = 0; i < valueList.Count; i++)
                            valueList[i] *= 0.022m;
                        break;
                }

                if (values.Count == 0)
                    values.AddRange(valueList);
                else
                    for (int i = 0; i < values.Count; i++)
                        values[i] += valueList[i];
            }

            Hero = new Hero()
            {
                STR = (int)values[0],
                INT = (int)values[1],
                VIT = (int)values[2],
                DEX = (int)values[3],
                LUK = (int)values[4],
                ATK = (int)values[5],
                DEF = (int)values[6],
                HIT = (int)values[7],
                AGI = (int)values[8],
                HPX = (int)values[9],
                SPX = (int)values[10]
            };
        }
    }
}
