using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace test2
{
    public static class ServerCount
    {
        public static int count;
        public static int GetCount()
        {
            return count;
        }

        public static void AddToCount(int value)
        {
            count += value;
        }
    }
    public static class ServerCountAsync
    {
        private static ReaderWriterLockSlim writeNow = new ReaderWriterLockSlim();
        public static int GetCount()
        {
            int rez;
            writeNow.EnterReadLock();
            try 
            { 
                rez = ServerCount.GetCount();
            }
            finally
            {
                writeNow.ExitReadLock();
            }
            return rez;
        }

        public static void AddToCount(int value)
        {
            writeNow.EnterWriteLock();
            try
            {
                ServerCount.AddToCount(value);
            }
            finally
            {
                writeNow.ExitWriteLock();
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
