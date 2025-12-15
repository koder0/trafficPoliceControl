using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace trafficPoliceControl
{
    internal class Tasks
    {
        List<controlHours> dataList = new List<controlHours>();
        public void inputHours(){
            bool noError = true;
            string hour;
            short Shour;
            while (noError)
            {
                Console.Write("Enter number of hours for traffic control: ");
                hour = Console.ReadLine();
                Shour = Convert.ToInt16(hour);
                if (Shour > 0 && Shour < 32767)
                {
                    controlHours hours = new controlHours(Shour);
                    dataList.Add(hours);

                    noError = false;
                    break;
                }
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }
            


        }
        public void generateSections()
        {
            char[] sections = { 'A', 'B', 'C', 'D', 'E' };
            Random r = new Random();
            foreach (var item in dataList)
            {
                for (int i = 0; i < item.controlCount; i++)
                {
                    for (int j = 0; j < sections.Length; j++)
                    {
                        char selectedSection = sections[r.Next(sections.Length)];
                        Console.Write(selectedSection);
                        if((j+1) % 5 == 0)
                        {
                            Console.WriteLine();
                        }
                    }

                    if ((i+1) % 5 == 0)
                    {
                        Console.WriteLine();
                    }
                }
            }
            
        }
    }
}
