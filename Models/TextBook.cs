using System;

namespace LibrarySystem.Models
{
    // 教材类，继承 LibraryItem
    public class TextBook : LibraryItem
    {
        // 私有只读字段
        private readonly string publisher;
        // 公共属性
        public string Publisher => publisher;

        // 构造函数
        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook) // 调用基类构造函数
        {
            this.publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        // 实现抽象方法
        public override string GetDetails()
            => $"[TextBook] {Title} — Publisher: {Publisher}";
    }
}
