using System;
using System.Threading;

class Binaryclock 
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            DateTime now = DateTime.Now;

            int[] digits = GetDigitsFromTime(
                now.Hour,
                now.Minute,
                now.Second
            );

            Console.WriteLine("    H  H  M  M  S  S");

            int[] bitValues = { 8, 4, 2, 1 };

            foreach (int bit in bitValues)
            {
                Console.Write(bit + " | ");

                for (int i = 0; i < digits.Length; i++)
                {
                    bool isOn = (digits[i] & bit) != 0;
                    Console.Write(isOn ? "1  " : "0  ");
                    
                }

                Console.WriteLine();
            }

            Thread.Sleep(1000);
        }
    }

    static int[] GetDigitsFromTime(int h, int m, int s)
    {
        return new int[]
        {
            h / 10, h % 10,
            m / 10, m % 10,
            s / 10, s % 10
        };
    }
}
