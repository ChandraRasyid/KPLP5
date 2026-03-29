using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul5_103082400003
{
    internal class HaloGeneric
    {
        public void SapaUser<T>(T nama)
        {
            Console.WriteLine($"Halo {nama}!");
        }
    }
}
