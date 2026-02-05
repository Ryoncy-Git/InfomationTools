using System;
using System.Collections;

namespace RyoncyTools.Infomation
{
    static class EntropyCalculate
    {
        static void Main()
        {
            string input = "";
            int b = 0;
            List<double> probabilitys = new List<double>();
            double entropy = 0;


            Console.WriteLine("エントロピー計算をします。");
            Console.WriteLine("対数の底を入力してください。(整数値)");
            b = int.Parse(Console.ReadLine());

            Console.WriteLine("確率をカンマ区切りで少数で入力してください。(ケツカンマはやめて)");
            Console.WriteLine("例：0.25, 0.25, 0.25, 0.25");
            input = Console.ReadLine();

            input = input.Replace(" ", "");

            string[] values = input.Split(',');
            foreach (string v in values)
            {
                probabilitys.Add(double.Parse(v));
            }

            foreach (double p in probabilitys)
            {
                entropy -= p * Math.Log(p, b);
            }

            Console.Write("エントロピー : " + entropy);
            return;
        }
    }
}