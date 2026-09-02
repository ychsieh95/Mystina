using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mystina.Pages
{
    public class UpdatedLogsModel : PageModel
    {
        public Dictionary<DateTime, List<string>> UpdatedLogList { get; private set; } =
            new Dictionary<DateTime, List<string>>()
            {
                {
                    new DateTime(2026, 08, 02),
                    new List<string>()
                    {
                        "[修　正] 英雄名稱錯字",
                        "[修　正] 英雄等級屬性上限計算公式"
                    }
                },
                {
                    new DateTime(2023, 02, 05),
                    new List<string>()
                    {
                        "[修　正] 英雄數值計算機誤差"
                    }
                },
                {
                    new DateTime(2022, 08, 30),
                    new List<string>()
                    {
                        "[新　增] 新增文字碎片資訊"
                    }
                },
                {
                    new DateTime(2022, 05, 15),
                    new List<string>()
                    {
                        "[新　增] 新增 5 張英雄技能卡數據"
                    }
                },
                {
                    new DateTime(2022, 05, 08),
                    new List<string>()
                    {
                        "[新　增] 新增 40 張角色裝備圖"
                    }
                },
                {
                    new DateTime(2022, 04, 11),
                    new List<string>()
                    {
                        "[新　增] 新增 46 張英雄裝備卡"
                    }
                },
                {
                    new DateTime(2021, 12, 08),
                    new List<string>()
                    {
                        "[新　增] 新增 10 張神魔英雄卡資訊圖片",
                        "[新　增] 新增 10 張神魔英雄裝備卡圖片"
                    }
                },
                {
                    new DateTime(2021, 10, 03),
                    new List<string>()
                    {
                        "[新　增] 藥物製作"
                    }
                },
                {
                    new DateTime(2021, 08, 04),
                    new List<string>()
                    {
                        "[新　增] 角色第三次轉生資訊",
                        "[修　正] 被動技能卡頁面顯示問題",
                        "[最佳化] 轉生任務頁面"
                    }
                },
                {
                    new DateTime(2021, 07, 26),
                    new List<string>()
                    {
                        "[新　增] 術士 LV.1-LV.80 角色裝備圖"
                    }
                },
                {
                    new DateTime(2021, 07, 21),
                    new List<string>()
                    {
                        "[新　增] 英雄技能卡頁面",
                        "[新　增] 英雄被動技能卡頁面"
                    }
                },
                {
                    new DateTime(2021, 07, 03),
                    new List<string>()
                    {
                        "[最佳化] 英雄符石頁面"
                    }
                },
                {
                    new DateTime(2021, 06, 26),
                    new List<string>()
                    {
                        "[新　增] 轉生任務",
                        "[新　增] 新增 234 張英雄裝備卡圖片"
                    }
                },
                {
                    new DateTime(2021, 06, 19),
                    new List<string>()
                    {
                        "[修　正] 英雄計算機數值計算錯誤",
                        "[修　正] 英雄符石數值計算錯誤",
                        "[修　正] 世界地圖、星曜任務、裝備加工字首計算公式"
                    }
                },
                {
                    new DateTime(2021, 03, 18),
                    new List<string>()
                    {
                        "[新　增] 隱私權政策",
                        "[新　增] 資源區"
                    }
                },
                {
                    new DateTime(2021, 02, 18),
                    new List<string>()
                    {
                        "[新　增] 新增 10 張神魔英雄卡資訊圖片",
                        "[新　增] 新增 10 張神魔英雄裝備卡圖片"
                    }
                },
                {
                    new DateTime(2021, 02, 04),
                    new List<string>()
                    {
                        "[新　增] 新增 49 張英雄卡資訊圖片",
                        "[新　增] 新增 80 張英雄裝備卡圖片",
                        "[更　新] 更新地圖圖片",
                        "[最佳化] 最佳化英雄列表與英雄詳細版面"
                    }
                },
                {
                    new DateTime(2021, 02, 02),
                    new List<string>()
                    {
                        "[新　增] 新增 12 張英雄卡資訊",
                        "[新　增] 新增 28 張英雄裝備卡資訊與圖片",
                        "[最佳化] 最佳化英雄列表與英雄詳細版面"
                    }
                },
                {
                    new DateTime(2021, 01, 31),
                    new List<string>()
                    {
                        "[新　增] 新增 34 張英雄裝備卡資訊",
                        "[最佳化] 最佳化英雄列表與英雄詳細版面",
                        "[最佳化] 資料庫最佳化"
                    }
                },
                {
                    new DateTime(2020, 07, 01),
                    new List<string>()
                    {
                        "[最佳化] 更新界面為 Bootstrap Material Design" // https://fezvrasta.github.io/bootstrap-material-design/
                    }
                },
                {
                    new DateTime(2020, 06, 08),
                    new List<string>()
                    {
                        "[新　增] 留言板功能",
                        "[最佳化] 最佳化移動式裝置版面"
                    }
                },
                {
                    new DateTime(2020, 05, 20),
                    new List<string>()
                    {
                        "網站上線！提供英雄與裝備卡交叉搜尋、數值計算，以及世界地圖功能。"
                    }
                }
            };

        public void OnGet() { }
    }
}
