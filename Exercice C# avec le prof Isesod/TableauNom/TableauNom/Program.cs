using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TableauNom
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] table = {"PRISCA","JEREMIE", "AZORA","GUSTAVIE", "JEANNETTE","JM"};
            for (int i = 0; i < table.Length ; i++ )
            {
                Console.WriteLine(table[i]);
            }
            
            Console.ReadKey();
        }
        
    }
}
