using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 簡易人工智慧程式__性向測驗
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int editor_x = 80;
            int editor_y = 60;
            int market_x = 40;
            int market_y = 90;
            int x, y;
            Console.WriteLine($"編輯部門英文測驗平均為{editor_x}，社會測驗平均為{editor_y}");
            Console.WriteLine($"行銷部門英文測驗平均為{market_x}，社會測驗平均為{market_y}");
            Console.Write("請輸入新人的英文測驗成績：");
            x = int.Parse(Console.ReadLine());
            Console.Write("請輸入新人的社會測驗成績：");
            y = int.Parse(Console.ReadLine());
            double e_dist=Math.Pow((Math.Pow((x - editor_x), 2) + Math.Pow((y - editor_y), 2)), 0.5);
            double m_dist=Math.Pow((Math.Pow((x - market_x), 2) + Math.Pow((y - market_y), 2)), 0.5);
            Console.WriteLine($"新人與編輯部門的差異為{e_dist:f2}");
            Console.WriteLine($"新人與行銷部門的差異為{m_dist:f2}");

            if (e_dist < m_dist)
            {
                Console.WriteLine("新人較適合編輯部門");
            }
            else
            {
                Console.WriteLine("新人較適合行銷部門");
            }
        }
    }
}
