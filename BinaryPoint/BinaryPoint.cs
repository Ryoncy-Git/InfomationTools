using System;
using System.Collections;

namespace RyoncyTools.Infomation
{
    static class EntropyCalculate
    {
        static void Main()
        {
            double number = 0;
            string output = "";

            Console.WriteLine("小数を2進数に変換します。");
            Console.WriteLine("小数点以下のみを表示します。整数部分は表示されません。");
            Console.WriteLine("小数を入力してください。(10進数)");
            number = double.Parse(Console.ReadLine());
            number -= (int)number;

            for(int i = 1; i < 17; i++) // 16桁表示する
            {
                double buff = Math.Pow(2, -i);
                // Console.WriteLine($"Debug : i = {i}, pow = {buff}");
                if(number >= buff)
                {
                    number -= buff;
                    output = output + "1";
                }
                else
                {
                    output = output + "0";
                }

                if(i % 4 == 0)
                {
                    output = output + " ";
                }
            }

            Console.WriteLine("2進数に変換完了");
            Console.WriteLine("小数点以下 ： " + output);
            return;
        }
    }
}