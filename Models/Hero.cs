namespace Mystina.Models
{
    public class Hero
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
        /// 拜官
        /// </summary>
        public OccupationType Occupation { get; set; }

        /// <summary>
        /// 命別
        /// </summary>
        public string Fate { get; set; }

        /// <summary>
        /// 屬性
        /// </summary>
        public AttributeType Attribute { get; set; }

        /// <summary>
        /// 個性
        /// </summary>
        public PersonalityType Personality { get; set; }

        /// <summary>
        /// 數值（LV.40 五項屬性總和）
        /// </summary>
        public QualityType Quality { get; set; }

        /// <summary>
        /// 力量
        /// </summary>
        public int STR { get; set; }

        /// <summary>
        /// 智慧
        /// </summary>
        public int INT { get; set; }

        /// <summary>
        /// 體質
        /// </summary>
        public int VIT { get; set; }

        /// <summary>
        /// 敏捷
        /// </summary>
        public int DEX { get; set; }

        /// <summary>
        /// 運氣
        /// </summary>
        public int LUK { get; set; }

        /// <summary>
        /// 攻擊力
        /// </summary>
        public int ATK { get; set; }

        /// <summary>
        /// 防禦力
        /// </summary>
        public int DEF { get; set; }

        /// <summary>
        /// 命中值
        /// </summary>
        public int HIT { get; set; }

        /// <summary>
        /// 閃避值
        /// </summary>
        public int AGI { get; set; }

        /// <summary>
        /// HP
        /// </summary>
        public int HPX { get; set; }

        /// <summary>
        /// SP
        /// </summary>
        public int SPX { get; set; }

        /// <summary>
        /// 積極度
        /// </summary>
        public int Positivity { get; set; }

        /// <summary>
        /// 裝備卡資訊
        /// </summary>
        public List<EquipmentCard> EquipmentCards { get; set; } = new List<EquipmentCard>();

        /// <summary>
        /// 天生技
        /// </summary>
        public string IntrinsicSkill { get; set; }

        /// <summary>
        /// 天生技說明
        /// </summary>
        public string IntrinsicSkillDetail { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Guid { get; set; }
    }

    public enum OccupationType
    {
        仙士,
        策士,
        武者,
        響馬,
        工匠,
        全職
    }

    public enum AttributeType
    {
        金,
        木,
        水,
        火,
        土,
        無
    }

    public enum PersonalityType
    {
        掃蕩,
        誘敵,
        巡邏,
        護衛,
        巡狩,
        掠陣,
        固守,
        狙擊
    }

    public enum QualityType
    {
        _1920,
        _1820,
        _1800,
        _1020,
        _950,
        _870,
        _780,
        _770,
        _750
    }
}
