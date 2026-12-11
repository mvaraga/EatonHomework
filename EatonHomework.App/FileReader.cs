using System;
using System.Collections.Generic;
using System.Text;

namespace EatonHomework.App
{
    internal class FileReader
    {
        public string[] ReadFile(string path)
        {
            return File.ReadAllLines(path);
        }

        

    }
}
