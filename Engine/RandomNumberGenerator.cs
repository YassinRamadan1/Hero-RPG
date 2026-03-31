using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine
{
    internal static class RandomNumberGenerator
    {
        private static Random _random = new Random();
        public static int WholeNumberBetween(int min, int max)
        {
            return _random.Next(min, max + 1);
        }

    }
}
