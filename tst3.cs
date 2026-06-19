using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;

namespace tst3
{
    public enum LevelsLod
    {
        INFO,
        WARN,
        ERROR,
        DEBUG
    }
    public struct logValues
    {
        public DateTime DateLog { get; set; }
        public string TimeStringLog { get; set; }
        public LevelsLod LevelLog { get; set; }
        public string MetodLog { get; set; }
        public string MessegeLog { get; set; }

        public override string ToString() => $"{DateLog:dd-MM-yyyy} {TimeStringLog}    {LevelLog}    {MetodLog}  {MessegeLog}";//
    }
    public abstract class logValuesRead
    {
        protected char separator;
        public abstract string DateFormat();
        public bool readDateAndTime(string subString, out DateTime dateLog, out string timeString)
        {
            bool rez = true;
            DateTime date;
            timeString = "";
            dateLog = DateTime.Now;

            if (DateTime.TryParse(subString, out date))//время в читаемом формате
            {
                int spaceNum = subString.IndexOf(' ');
                timeString = subString.Substring(spaceNum + 1, subString.Length - spaceNum - 1);
                subString = subString.Substring(0, spaceNum);
            }
            else
                rez = false;

            if (rez && DateTime.TryParseExact(subString, DateFormat(), CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                dateLog = date;
            }
            else
                rez = false;

            return rez;
        }
        public bool readLevel(string subString, out LevelsLod logLvl)
        {
            bool rez = true;
            LevelsLod lvl;
            logLvl = LevelsLod.INFO;
            int t;

            if (subString == "INFORMATION")
                subString = "INFO";
            if (subString == "WARNING")
                subString = "WARN";

            if (Enum.TryParse(subString, out lvl) && ! int.TryParse(subString, out t))
            {
                logLvl = lvl;
            }
            else
                rez = false;

            return rez;
        }
        public bool readAfterDate(string logString, out LevelsLod logLvl, out string method, out string message)
        {
            bool rez = true;
            logLvl = LevelsLod.INFO;
            method = "DEFAULT";
            message = "";
            int numSeparator = logString.IndexOf(separator);
            string SubString = logString.Substring(0, numSeparator);
            logString = logString.Substring(numSeparator + 1, logString.Length - numSeparator - 1);
            numSeparator = logString.IndexOf(separator);

            LevelsLod lvl;
            if (rez && readLevel(SubString, out lvl))
            {
                logLvl = lvl;
                if (numSeparator > -1)
                {
                    SubString = logString.Substring(0, numSeparator);
                    logString = logString.Substring(numSeparator + 1, logString.Length - numSeparator - 1);
                    numSeparator = logString.IndexOf(separator);
                }
                else
                {
                    SubString = logString;
                    logString = "";
                }
            }
            else
                rez = false;

            if (rez && numSeparator == -1)
            {
                if (logString.Length > 0)
                {
                    method = SubString;
                    message = logString;
                }
                else
                {
                    message = SubString;
                }
            }
            else
            {
                rez = false;// в строке лишние данные или разделители
            }

            return rez;
        }
        public abstract bool IsStringReading(string old, out logValues valueLog);
    }
    public class ReadFormatNoSpace : logValuesRead
    {
        public override string DateFormat()
        {
            return "yyyy-MM-dd";
        }
        public ReadFormatNoSpace()
        {
            separator = '|';
        }
        public void NewSeparator(char newSeparator)
        {
            if (newSeparator != ' ')
                separator = newSeparator;
        }
        public override bool IsStringReading(string logString, out logValues valueLog)
        {
            bool rez = true;
            int numSeparator = logString.IndexOf(separator);
            valueLog = new logValues();

            if (numSeparator > -1)
            {
                string SubString = logString.Substring(0, numSeparator);
                logString = logString.Substring(numSeparator + 1, logString.Length - numSeparator - 1);
                numSeparator = logString.IndexOf(separator);
                if (numSeparator == -1)
                    rez = false;// недостаточно полей, должны быть хотя бы дата, левел и сообщение

                DateTime dateLog;
                string timeString;
                if (rez && readDateAndTime(SubString, out dateLog, out timeString))
                {
                    valueLog.DateLog       = dateLog;
                    valueLog.TimeStringLog = timeString;
                }
                else
                    rez = false;

                LevelsLod logLvl;
                string method, message;
                if (rez && readAfterDate(logString, out logLvl, out method, out message))
                {
                    valueLog.LevelLog   = logLvl;
                    valueLog.MetodLog   = method;
                    valueLog.MessegeLog = message;
                }
                else
                    rez = false;
            }
            else
                rez = false;
            return rez;
        }
    }
    public class ReadFormatSpace : logValuesRead
    {
        public override string DateFormat()
        {
            return "dd.MM.yyyy";
        }
        public ReadFormatSpace()
        {
            separator = ' ';
        }
        public override bool IsStringReading(string logString, out logValues valueLog)
        {
            bool rez = true;
            int numSeparator = logString.IndexOf(separator);
            numSeparator = logString.IndexOf(separator, numSeparator + 1);
            valueLog = new logValues();

            if (numSeparator > -1)
            {
                string subString = logString.Substring(0, numSeparator);
                logString = logString.Substring(numSeparator + 1, logString.Length - numSeparator - 1);
                numSeparator = logString.IndexOf(separator);
                if (numSeparator == -1)
                    rez = false;// недостаточно полей, должны быть хотя бы дата, левел и сообщение

                DateTime dateLog;
                string timeString;
                if (rez && readDateAndTime(subString, out dateLog, out timeString))
                {
                    valueLog.DateLog = dateLog;
                    valueLog.TimeStringLog = timeString;
                }
                else
                    rez = false;

                LevelsLod logLvl;
                string method, message;
                if (rez && readAfterDate(logString, out logLvl, out method, out message))
                {
                    valueLog.LevelLog   = logLvl;
                    valueLog.MetodLog   = method;
                    valueLog.MessegeLog = message;
                }
                else
                    rez = false;
            }
            else
                rez = false;
            return rez;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            logValues valueLog;
            string fileOldPath = "log.txt";
            string fileNewPath = "NewLog.txt";
            string fileProblemPath = "problems.txt";
            ReadFormatNoSpace noSpaceRead = new ReadFormatNoSpace();
            ReadFormatSpace spaceRead = new ReadFormatSpace();

            File.Create(fileNewPath).Close();
            File.Create(fileProblemPath).Close();

            using (StreamReader reader = new StreamReader(fileOldPath))
            {
                StreamWriter writerNew = new StreamWriter(fileNewPath);
                StreamWriter writerErr = new StreamWriter(fileProblemPath);
                string line;
                while((line = reader.ReadLine()) != null)
                {
                    if (noSpaceRead.IsStringReading(line, out valueLog))
                    {
                         writerNew.WriteLine(valueLog.ToString());
                    }
                    else
                    {
                        if (spaceRead.IsStringReading(line, out valueLog))
                        {
                            writerNew.WriteLine(valueLog.ToString());
                        }
                        else
                        {
                            writerErr.WriteLine(line);
                        }
                    }
                }
                writerNew.Close();
                writerErr.Close();
            }
        }
    }
}
