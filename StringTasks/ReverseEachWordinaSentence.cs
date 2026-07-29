using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpPrograms.StringTasks
{
    internal class ReverseEachWordinaSentence
    {
        public string fun_ReverseEachWordinaSentence(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            StringBuilder sb = new StringBuilder(str.Length);
            string[] words = str.Split(' ');
            for (int wordIndex = 0 ; wordIndex < words.Length; wordIndex++)
            {
                for(int index = words[wordIndex].Length-1; index >= 0; index--)
                {
                    sb.Append(words[wordIndex][index]);
                }
                if(wordIndex < words.Length-1)
                {
                    sb.Append(" ");
                }
            }

            return sb.ToString();
        }
    }
}
