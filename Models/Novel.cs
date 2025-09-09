using System;

namespace LibrarySystem.Models
{
    // 小说类，继承 LibraryItem
    public class Novel : LibraryItem
    {
        // 私有只读字段
        private readonly string author;
        // 公共属性
        public string Author => author;

        // 构造函数
        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novels) // 调用基类构造函数
        {
            this.author = author ?? throw new ArgumentNullException(nameof(author));
        }

        // 实现抽象方法
        public override string GetDetails()
            => $"[Novel] {Title} — by {Author}";
    }
}
