static class StringWork
{
    public static bool IsCanStringCompress(string old, out string shortString)
    {
        int numSimbol = 1, countLetter = 1, length = old.Length;
        char lastLetter = old[0];
        bool rez = true;
        if (length > 1)
        {
            shortString = old.Substring(0, 1);
            while (numSimbol < length)
            {
                if (old[numSimbol] == lastLetter)
                {
                    countLetter++;
                }
                else
                {
                    if (countLetter > 1)
                        shortString += countLetter.ToString();
                    countLetter = 1;
                    lastLetter = old[numSimbol];
                    shortString += old.Substring(numSimbol, 1);

                    if (char.IsDigit(lastLetter))//в исходной строке присутсвуют цифры
                    {
                        rez = false;
                        break;
                    }
                }
                numSimbol++;
            }
            if (countLetter > 1)
                shortString += countLetter.ToString();
        }
        else
            shortString = old;
        return rez;
    }
    public static string StringDecompress(string old)
    {
        int numSimbol = 1, countLetter = 0, length = old.Length;
        string lastLetter = old.Substring(0, 1);
        string rez;
        if (length > 1)
        {
            rez = old.Substring(0, 1);
            while (numSimbol < length)
            {
                if (char.IsDigit(old, numSimbol))
                {
                    countLetter = countLetter * 10 + (old[numSimbol] - '0');
                }
                else
                {
                    if (countLetter > 1)
                    {
                        countLetter--;
                        while (countLetter > 0)
                        {
                            rez += lastLetter;
                            countLetter--;
                        }
                    }
                    lastLetter = old.Substring(numSimbol, 1);
                    rez += old.Substring(numSimbol, 1);
                }
                numSimbol++;
            }
            if (countLetter > 1)
            {
                countLetter--;
                while (countLetter > 0)
                {
                    rez += lastLetter;
                    countLetter--;
                }
            }
        }
        else
            rez = old;
        return rez;
    }
}

class Program
{
    static void Main(string[] args)
    {
        string longS = "aaabbcccdde";
        string shortS;
        if (StringWork.IsCanStringCompress(longS, out shortS))
        {
            Console.WriteLine(shortS);
            Console.WriteLine(StringWork.StringDecompress(shortS));
        }
    }
}