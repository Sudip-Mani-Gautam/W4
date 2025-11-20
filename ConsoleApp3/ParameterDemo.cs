using System;

namespace ConsoleApp1
{
    public class ParameterDemo
    {
        // 1. Using ref parameter
        public void Increase(ref int number)
        {
            number += 10;
        }

        // 2. Using out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Sudip Mani Gautam";   // assign your full name here
        }

        // 3. Using params keyword
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
