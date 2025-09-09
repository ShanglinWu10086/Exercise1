using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem.Models
{
    // 图书馆管理类
    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog = new(); // 所有物品
        private readonly List<Member> members = new();      // 所有成员

        // 添加物品
        public void AddItem(LibraryItem item) => catalog.Add(item);

        // 注册成员
        public void RegisterMember(Member member) => members.Add(member);

        // 显示所有物品
        public void ShowCatalog()
        {
            if (catalog.Count == 0)
            {
                Console.WriteLine("Catalog is empty.");
                return;
            }
            foreach (var item in catalog)
            {
                Console.WriteLine($"ID: {item.Id} | {item.GetDetails()}");
            }
        }

        // 按 ID 查找物品
        public LibraryItem? FindItemById(int id) => catalog.Find(i => i.Id == id);

        // 按姓名查找成员
        public Member? FindMemberByName(string name)
            => members.Find(m => m.Name == name);
    }
}
