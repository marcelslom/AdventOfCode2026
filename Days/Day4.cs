using System;
using System.Collections.Generic;
using System.Text;

namespace Days
{
    public class Day4 : ISolution
    {
        public string Part1(string[] input)
        {
            var result = 0;
            foreach (var barcode in input)
            {
                if (barcode.All(x => x == '?'))
                {
                    result++;
                    continue;
                }

                for (var seqLen = 1; seqLen <= barcode.Length; seqLen++)
                {
                    if (CheckSequenceLength(barcode, seqLen))
                    {
                        result += seqLen;
                        break;
                    }
                }
            }

            return result.ToString();
        }

        private bool CheckSequenceLength(string barcode, int sequenceLength)
        {
            for (var index = 0; index < sequenceLength; index++)
            {
                if (!CheckCollisions(barcode, sequenceLength, index))
                {
                    return false;
                }
            }

            return true;
        }

        private bool CheckCollisions(string barcode, int sequenceLength, int startIndex)
        {
            var foundChar = '.';
            for (var i = startIndex; i < barcode.Length; i+= sequenceLength)
            {
                if (barcode[i] == '?')
                {
                    continue;
                }

                if(foundChar == '.')
                {
                    foundChar = barcode[i];
                    continue;
                }

                if (barcode[i] != foundChar)
                {
                    return false;
                }
            }

            return true;
        }

        public string Part2(string[] input)
        {
            var sb = new StringBuilder();
            foreach (var item in input)
            {
                sb.Append(item);
            }

            var barcode = sb.ToString();

            for (var seqLen = 1; seqLen <= barcode.Length; seqLen++)
            {
                if (CheckSequenceLength(barcode, seqLen))
                {
                    return seqLen.ToString();
                }
            }

            return "ERROR";
        }
    }
}
