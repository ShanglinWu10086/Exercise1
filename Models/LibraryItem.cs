using System;

namespace LibrarySystem.Models
{
    // 定义物品类型
    public enum ItemType
    {
        Novels,
        Magazine,
        TextBook
    }

    // 抽象基类：图书馆物品
    public abstract class LibraryItem
    {
        // 私有字段：只读
        private readonly int id;
        private readonly string title;
        private readonly ItemType itemType;

        // 公共只读属性（外部只能读取，不能修改）
        public int Id => id;
        public string Title => title;
        public ItemType ItemType => itemType;

        // 构造函数：初始化时传入 id, title, ItemType
        protected LibraryItem(int id, string title, ItemType itemType)
        {
            this.id = id;
            this.title = title ?? throw new ArgumentNullException(nameof(title));
            this.itemType = itemType;
        }

        // 抽象方法：子类必须实现
        public abstract string GetDetails();
    }
}
