using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D1
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay1.txt");
        public static Dictionary<int, int> Numbers = new ();
        public int Part1() 
        {
            int answer = 1;


            foreach (var line in Lines)
            {
                int number = int.Parse(line);
                if(Numbers.ContainsKey(number))
                {
                    Numbers[number]++;
                }
                else
                {
                    Numbers[number] = 1;
                }
            }

            var sub = Numbers.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();
            
            foreach(var num in sub)
            {
               answer *= num;
            }


            return answer;
        }

        public int Part2()
        {
            int answer = 1;


            var sub = Numbers.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToList();
            

            foreach (var num in sub)
            {
                answer *= num;
            }


            return answer;


            return answer;
        }

    }
}
