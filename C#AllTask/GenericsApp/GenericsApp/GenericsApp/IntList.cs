using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsApp
{
    internal class IntList
    {
        private int[] _numbers = [];
        public void Add(int num)
        {
            Array.Resize(ref _numbers, _numbers.Length + 1);
        }
    }
}
