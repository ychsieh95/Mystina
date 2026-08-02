namespace Mystina.Models
{
    public class EquipmentCard
    {
        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 等級
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 能力
        /// </summary>
        public AdditionalType AdditionalType { get; set; }

        /// <summary>
        /// 數值
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// 專卡倍率
        /// </summary>
        public int Magnification { get; set; }

        /// <summary>
        /// 說明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 專卡英雄
        /// </summary>
        public Hero ExclusiveHero { get; set; }

        /// <summary>
        /// 專卡英雄名稱
        /// </summary>
        public string ExclusiveHeroName { get; set; }

        /// <summary>
        /// 專卡英雄 Guid
        /// </summary>
        public string ExclusiveHeroGuid { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Guid { get; set; }

        public string ToString(string character = "+") =>
            $"{Enum.GetName(typeof(AdditionalType), AdditionalType)}{character}{Value}";
    }

    public enum AdditionalType
    {
        力量,
        智慧,
        體質,
        敏捷,
        運氣,
        攻擊力,
        防禦力,
        命中值,
        閃避值,
        HP,
        SP,
        全,
        無
    }
}
