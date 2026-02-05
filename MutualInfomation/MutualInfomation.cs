using System;

namespace RyoncyTools.Infomation
{
    static class MutualInfomation
    {
        static void Main()
        {
            Console.WriteLine("相互情報量を計算します。");
            Console.WriteLine("大きさを入力してください");
            string input = Console.ReadLine();
            int size = int.Parse(input);


            double[,] p = new double[size, size];
            string[] inputs = new string[size];
            
            Console.WriteLine("確率を入力してください。（表そのまま）");
            for(int j = 0; j < size; j++)
            {
                input = Console.ReadLine();
                input = input.Replace(" ", "");
                inputs = input.Split(",");                

                for(int i = 0; i < size; i++)
                {
                    p[i, j] = double.Parse(inputs[i]);
                }
            }

            double[] sumHol = new double[size], sumVer = new double[size];

            for(int i = 0; i < size; i++)
            {
                for(int j = 0; j <size; j++)
                {
                    sumHol[i] += p[j, i];
                    sumVer[i] += p[i, j];
                }
            }

            
            double I = 0;
            for(int i = 0; i < size; i++)
            {
                for(int j = 0; j < size; j++)
                {
                    double buff = sumHol[j] * sumVer[i];
                    // Console.WriteLine("Debug : buff " + buff);
                    // Console.WriteLine("Debug : p " + p[i, j]);
                    if(buff == 0 || p[i, j] == 0)
                        continue;

                    I += p[i, j] * Math.Log(p[i, j] / buff, 2); 
                    // Console.WriteLine("Debug : I " + I);
                }
            }-

            Console.WriteLine("相互情報量 ： " + I);
        }
    }
}