using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mystina.Pages.Resources.RoleReuipmentImages
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Role { get; set; }

        public string PageTitle { get; private set; }
        public string RoleImageDirName { get; private set; }
        public int MinLevel { get; private set; }
        public int MaxLevel { get; private set; }



        public void OnGet()
        {
            // 漢語拼音
            switch (Role)
            {
                case "ba-wang":
                    PageTitle = "霸王";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "shu-shi":
                    PageTitle = "術士";
                    RoleImageDirName = Role;
                    MinLevel = 1;
                    MaxLevel = 80;
                    break;
                case "xian-shu-shi":
                    PageTitle = "仙術士";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "sie-mo":
                    PageTitle = "血魔";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "yi-xian":
                    PageTitle = "醫仙";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "feng-shui-shi":
                    PageTitle = "風水師";
                    RoleImageDirName = Role;
                    MinLevel = 1;
                    MaxLevel = 80;
                    break;
                case "tian-shih":
                    PageTitle = "天師";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "qiao-jiang":
                    PageTitle = "巧匠";
                    RoleImageDirName = Role;
                    MinLevel = 1;
                    MaxLevel = 80;
                    break;
                case "ji-guan-jiang":
                    PageTitle = "機關匠";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                case "ya-sing-jhe":
                    PageTitle = "夜行者";
                    RoleImageDirName = Role;
                    MinLevel = 60;
                    MaxLevel = 100;
                    break;
                default:
                    PageTitle = "各";
                    RoleImageDirName = "";
                    break;
            }
            PageTitle += "角色裝備圖";
        }
    }
}
