using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class MenuForm
    {
        public MenuForm()
        {
            ChildItems = new List<MenuForm>();
        }

        public long MenuId { get; set; }

        public string MenuName { get; set; }

        public int MenuLevel { get; set; }

        public int MenuRank { get; set; }

        public long? ParentMenuId { get; set; }

        public MenuForm Parent { get; set; }

        public IList<MenuForm> ChildItems { get; set; }

        public void AddChildItem(MenuForm childItem)
        {
            childItem.Parent = this;
            ChildItems.Add(childItem);
        }

        public HashSet<long> MenuList { get; set; }

        public HashSet<long> ChildMenuList { get; set; }
        public bool IsPublished { get; set; }
    }

}
