namespace Mystina.Models
{
    public class Quest
    {
        /// <summary>
        /// 任務地區
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 任務名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 任務流程
        /// </summary>
        public string Steps { get; set; }

        /// <summary>
        /// 任務起點
        /// </summary>
        public string StartPoint { get; set; }

        /// <summary>
        /// 任務條件
        /// </summary>
        public string Conditions { get; set; }

        /// <summary>
        /// 任務獎勵經驗值
        /// </summary>
        public int ExperiencePoints { get; set; }

        /// <summary>
        /// 任務獎勵名聲
        /// </summary>
        public int Fames { get; set; }

        /// <summary>
        /// 任務獎勵金幣
        /// </summary>
        public int Coins { get; set; }

        /// <summary>
        /// 任務獎勵其它
        /// </summary>
        public string OthersAward { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Guid { get; set; }

        public string AwardsToString()
        {
            string awardStr = "";
            if (ExperiencePoints != 0)
                awardStr += $"{(string.IsNullOrEmpty(awardStr) ? "" : "\n")}經驗值：{ExperiencePoints}點";
            if (Fames != 0)
                awardStr += $"{(string.IsNullOrEmpty(awardStr) ? "" : "\n")}名　聲：{Fames}點";
            if (Coins != 0)
                awardStr += $"{(string.IsNullOrEmpty(awardStr) ? "" : "\n")}金　幣：{Coins}枚";
            if (!string.IsNullOrEmpty(OthersAward))
                awardStr += $"{(string.IsNullOrEmpty(awardStr) ? "" : "\n")}其　它：{OthersAward}";
            return awardStr;
        }
    }
}
