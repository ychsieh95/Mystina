namespace Mystina.Models
{
    public class SkillCard
    {
        /// <summary>
        /// 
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
        /// 屬性
        /// </summary>
        public AttributeType Attribute { get; set; }

        /// <summary>
        /// 主係數
        /// </summary>
        public AdditionalType MainCoefficient { get; set; }

        /// <summary>
        /// 次係數
        /// </summary>
        public AdditionalType SecondCoefficient { get; set; }

        /// <summary>
        /// 普卡消耗
        /// </summary>
        public int NormalSpx { get; set; }

        /// <summary>
        /// 普卡傷害
        /// </summary>
        public string NormalDamage { get; set; }

        /// <summary>
        /// 普卡 CD
        /// </summary>
        public int NormalCd { get; set; }

        /// <summary>
        /// 閃卡消耗
        /// </summary>
        public int SpecialSpx { get; set; }

        /// <summary>
        /// 閃卡傷害
        /// </summary>
        public string SpeciallDamage { get; set; }

        /// <summary>
        /// 閃卡 CD
        /// </summary>
        public int SpecialCd { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Guid { get; set; }
    }
}
