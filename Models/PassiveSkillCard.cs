namespace Mystina.Models
{
    public class PassiveSkillCard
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
        /// 屬性
        /// </summary>
        public AttributeType Attribute { get; set; }

        /// <summary>
        /// 主係數
        /// </summary>
        public AdditionalType AdditionalType { get; set; }

        /// <summary>
        /// 普卡數值
        /// </summary>
        public int NormalValue { get; set; }

        /// <summary>
        /// 閃卡數值
        /// </summary>
        public int SpecialValue { get; set; }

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
