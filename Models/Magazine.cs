namespace LibrarySystem.Models
{
    // 杂志类，继承 LibraryItem
    public class Magazine : LibraryItem
    {
        // 私有只读字段
        private readonly int issueNumber;
        // 公共属性
        public int IssueNumber => issueNumber;

        // 构造函数
        public Magazine(int id, string title, int issueNumber)
            : base(id, title, ItemType.Magazine) // 调用基类构造函数
        {
            this.issueNumber = issueNumber;
        }

        // 实现抽象方法
        public override string GetDetails()
            => $"[Magazine] {Title} — Issue #{IssueNumber}";
    }
}
