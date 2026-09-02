using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mystina.Pages.Heros
{
    public class CalculatorModel : PageModel
    {
        [BindProperty]
        public int Level { get; set; } = 0;
        [BindProperty]
        public int STR { get; set; } = 0;
        [BindProperty]
        public int INT { get; set; } = 0;
        [BindProperty]
        public int VIT { get; set; } = 0;
        [BindProperty]
        public int DEX { get; set; } = 0;
        [BindProperty]
        public int LUK { get; set; } = 0;
        [BindProperty]
        public decimal EquipmentCardRate1 { get; set; } = 1;
        [BindProperty]
        public int EquipmentCardValue1 { get; set; } = 0;
        [BindProperty]
        public decimal EquipmentCardRate2 { get; set; } = 1;
        [BindProperty]
        public int EquipmentCardValue2 { get; set; } = 0;
        [BindProperty]
        public decimal EquipmentCardRate3 { get; set; } = 1;
        [BindProperty]
        public int EquipmentCardValue3 { get; set; } = 0;

        /// <summary>
        /// 英雄 LV40 屬性點總和
        /// </summary>
        public int SummaryAttrAtLv40 { get; private set; }
        /// <summary>
        /// 目前等級屬性點總和
        /// </summary>
        public int CurrentSummaryAttr { get; private set; }
        /// <summary>
        /// 目前等級屬性點上限
        /// </summary>
        public int CurrentLimitAttr { get; private set; }
        /// <summary>
        /// 目前等級剩下可食用點數
        /// </summary>
        public int CurrentRsetAttr { get; private set; }
        /// <summary>
        /// 英雄此生剩下可食用點數
        /// </summary>
        public int LifeRsetAttr { get; private set; }
        /// <summary>
        /// 英雄防禦值（體質）計算
        /// </summary>
        public int DEF { get; private set; }
        /// <summary>
        /// 英雄閃避值（敏捷）計算
        /// </summary>
        public int AGI { get; private set; }

        /// <summary>
        /// 英雄命中值（敏捷）計算
        /// </summary>
        public int HIT { get; private set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            int summaryDiff = 0;
            if (EquipmentCardValue1 > 0)
                summaryDiff += (int)Math.Floor(EquipmentCardValue1 * EquipmentCardRate1);
            if (EquipmentCardValue2 > 0)
                summaryDiff += (int)Math.Floor(EquipmentCardValue2 * EquipmentCardRate2);
            if (EquipmentCardValue3 > 0)
                summaryDiff += (int)Math.Floor(EquipmentCardValue3 * EquipmentCardRate3);

            CurrentSummaryAttr = (int)(STR + INT + VIT + DEX + LUK - summaryDiff);
            SummaryAttrAtLv40 = CurrentSummaryAttr + ((40 - Level) * 18);

            CurrentLimitAttr = GetAttrLimit(Level);
            CurrentRsetAttr = CurrentLimitAttr - CurrentSummaryAttr;
            LifeRsetAttr = GetAttrLimit(100) - CurrentSummaryAttr;

            DEF = (int)((int)(VIT * 0.35m) * (1 + (Level / 100m))) + 10;
            HIT = (int)(DEX * 0.9m) + 10;
            AGI = (int)(DEX * 0.4m) + 10;
        }

        public int GetAttrLimit(int level)
        {
            return
                (( 0 <= level) && (level <=  80)) ? ( 500 + (level * 10) + (level / 10 * 100)) :
                ((81 <= level) && (level <=  85)) ? (1400 + (level * 10)                     ) :
                ((86 <= level) && (level <=  90)) ? (1500 + (level * 10)                     ) :
                ((91 <= level) && (level <=  95)) ? (1700 + (level * 10)                     ) :
                ((96 <= level) && (level <=  98)) ? (1800 + (level * 10)                     ) :
                ((99 <= level) && (level <= 100)) ? (2000 + (level * 10)                     ) : -1;
        }
    }
}
