using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using _16_1;

namespace _16_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string jsonString =String.Empty;
            using ( StreamReader sr = new StreamReader("../../../Tovars.json"))
            {
                jsonString = sr.ReadToEnd();
            }
            Tovar[] tovars = JsonSerializer.Deserialize<Tovar[]>(jsonString);
            Tovar maxTovar = tovars[0];
            foreach (Tovar tovar in tovars)
            {
                if (maxTovar.Price <tovar.Price)
                {
                    maxTovar=tovar;
                }
            }
            Console.WriteLine($"{maxTovar.Code} {maxTovar.Name} {maxTovar.Price}");
            Console.ReadKey();
        }
    }
}
