using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace IndQueue_Vysotskiy
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите имя файла");
                string file = Console.ReadLine();
                if (!File.Exists(file))
                {
                    Console.WriteLine("Файл не найден");

                }
                else
                {

                    var nums = File.ReadAllText(file).Split(' ').Where(v => !string.IsNullOrEmpty(v) || char.IsDigit(Convert.ToChar(v))).Select(int.Parse);
                    if (nums.Count() <= 0)
                    {
                        Console.WriteLine("Файл пуст");
                    }
                    else
                    {
                        Queue<int> a = new Queue<int>();
                        Queue<int> b = new Queue<int>();
                        var z = nums.Where(f => f < 0);
                        var x = nums.Where(c => c > 0);
                        var res = x.Concat(z);
                        foreach (var d in res)
                        {
                            Console.WriteLine(d);
                        }
                    }

                }
            }
            catch
            {
                Console.WriteLine("Неверный формат данных в файле");
            }
            Console.ReadLine();
        }
    }
}
