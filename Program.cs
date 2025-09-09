using System;
using LibrarySystem.Models;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. 创建图书馆管理对象
            var library = new LibraryManager();

            // 2. 添加物品
            library.AddItem(new Novel(1, "The Great Gatsby", "Jane Austen"));
            library.AddItem(new Magazine(2, "Science Weekly", 58));
            library.AddItem(new TextBook(3, "C# Programming Basics", "MIT Press"));

            // 3. 注册成员
            var alice = new Member("alice");
            var bob = new Member("bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            // 4. 显示目录
            Console.WriteLine("=== Catalog ===");
            library.ShowCatalog();
            Console.WriteLine();

            // 5. Alice 借 ID 1, 2, 3
            Console.WriteLine("=== Alice borrows items 1, 2, 3 ===");
            var item = library.FindItemById(1);
            if (item != null) Console.WriteLine(alice.BorrowItem(item));

            item = library.FindItemById(2);
            if (item != null) Console.WriteLine(alice.BorrowItem(item));

            item = library.FindItemById(3);
            if (item != null) Console.WriteLine(alice.BorrowItem(item));

            // 6. 尝试借第四件
            Console.WriteLine("\n=== Alice attempts to borrow a 4th item ===");
            var newItem = new Novel(4, "To Kill a Mockingbird", "George Orwell");
            library.AddItem(newItem);
            Console.WriteLine(alice.BorrowItem(newItem));

            // 7. 显示 Alice 已借物品
            Console.WriteLine("\n=== Alice's borrowed items ===");
            foreach (var borrowed in alice.GetBorrowedItems())
            {
                Console.WriteLine($"- {borrowed.GetDetails()}");
            }

            // 可选：演示归还
            Console.WriteLine("\n=== Alice returns item 2 ===");
            var returnItem = library.FindItemById(2);
            if (returnItem != null)
            {
                Console.WriteLine(alice.RetrunItems(returnItem));
            }
        }
    }
}
