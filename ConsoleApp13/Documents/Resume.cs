using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Documents
{
    public class Resume : Document
    {
        public override void Open()
        {
            Console.WriteLine("Resume open");
        }
    }
}
