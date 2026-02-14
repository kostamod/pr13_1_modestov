using System;
using System.Collections;

namespace modestov_pr13_1

{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList() { 1, 2, 3, "hello", 5.5 };
            ArrayList newList = new ArrayList() { "A", "B", "C", 100, 200 };

            Console.WriteLine("Исходный список:");
            PrintList(list);

            try
            {
                Console.Write("\nВведите индекс n1: ");
                int n1 = int.Parse(Console.ReadLine());

                if (n1 < 0 || n1 > list.Count)
                {
                    Console.WriteLine("Некорректный индекс n1!");
                    return;
                }

                list.InsertRange(n1, newList);

                Console.WriteLine("\nСписок после вставки новой коллекции:");
                PrintList(list);

                Console.Write("\nВведите количество элементов k для удаления: ");
                int k = int.Parse(Console.ReadLine());

                int n = n1 / 2;

                if (n < 0 || n + k > list.Count)
                {
                    Console.WriteLine("Нельзя удалить столько элементов с этого индекса!");
                    return;
                }

                list.RemoveRange(n, k);

                Console.WriteLine("\nИтоговый список после удаления:");
                PrintList(list);
            }
            catch
            {
                Console.WriteLine("Ошибка ввода данных!");
            }

            Console.ReadLine();
        }

        static void PrintList(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine("[" + i + "] = " + list[i]);
            }
        }
    }
}