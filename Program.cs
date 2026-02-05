using System;
using System.Xml.Linq;

namespace Assignemnt_4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            int id, unit;
            string name;

            Console.WriteLine("Enter user id:");
            id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter user name:");
            name = Console.ReadLine();

            Console.WriteLine("Enter unit consumed by the user:");
            unit = int.Parse(Console.ReadLine());

            double chargeRate = CalculateChargeRate(unit);
            double total = unit * chargeRate;
            double surcharge = CalculateSubCharge(total);

            Console.WriteLine($"Amount Charges @$ {chargeRate} per unit : {total}" +
                $"\nSurcharge Amount : {surcharge}\n" +
                $"Net Amount Paid By the Customer : {total + surcharge}");

            // 2.

            Dictionary<int, int> nums = new Dictionary<int, int>();

            AddElems(nums);

            Console.WriteLine("Frequency of all elements of array :");

            foreach (var record in nums)
            {
                Console.WriteLine($"{record.Key} occurs {record.Value} times");
            }

            // 3.

            Dictionary<int, int> nums1 = new Dictionary<int, int>();

            AddElems(nums1);

            Console.WriteLine("The unique elements found in the array are :");

            foreach (var record in nums1)
            {
                if(record.Value < 2) 
                    Console.WriteLine(record.Key);
            }
        }

        public static double CalculateChargeRate(int unit)
        {
            double chargeRate;

            switch (unit)
            {
                case <= 199:
                    chargeRate = 1.2;
                    break;
                case < 400:
                    chargeRate = 1.5;
                    break;
                case < 600:
                    chargeRate = 1.8;
                    break;
                default:
                    chargeRate = 2.0;
                    break;
            }
            return chargeRate;
        }

        public static double CalculateSubCharge(double num)
        {
            return num > 400 ? num * 0.15 : 0;
        }

        public static void AddElems(Dictionary<int, int> nums)
        {
            int numOfElems, num, value;

            Console.WriteLine("Input the number of elements to be stored in the array :");
            numOfElems = int.Parse(Console.ReadLine());

            Console.WriteLine($"Input {numOfElems} elements in the array :");

            for (int i = 0; i < numOfElems; i++)
            {
                Console.WriteLine($"element - {i} : ");
                num = int.Parse(Console.ReadLine());

                if (nums.TryGetValue(num, out value))
                    nums[num]++;
                else
                    nums.Add(num, 1);
            }
        }
    }
}
