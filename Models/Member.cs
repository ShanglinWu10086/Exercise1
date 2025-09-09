using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // 图书馆成员类
    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems = new(); // 已借物品列表

        public string Name => name;

        // 构造函数
        public Member(string name)
        {
            this.name = name ?? throw new ArgumentNullException(nameof(name));
        }

        // 借书：最多 3 件
        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                return "You cannot borrow more than 3 items.";
            }
            borrowedItems.Add(item);
            return $"{Name} borrowed: {item.Title}.";
        }

        // 归还书（spec 拼错为 RetrunItems，我们实现两个方法保证兼容）
        public string RetrunItems(LibraryItem item) => ReturnItem(item);

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return $"{Name} successfully returned: {item.Title}.";
            }
            return $"{item.Title} was not in {Name}'s borrowed items.";
        }

        // 获取已借物品列表
        public List<LibraryItem> GetBorrowedItems()
            => new List<LibraryItem>(borrowedItems);
    }
}
