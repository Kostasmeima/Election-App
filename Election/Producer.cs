using System;
using System.Threading;

namespace AirMonitors
{
    public class Producer
    {
        private static int runningThreads = 0;
        private static object locker = new object();

        public Thread T { get; }
        private bool finished;
        private PCQueue pcQueue;
        private ConfigData configData;
        private ILocationFileReader fileReader;

        public static int RunningThreads
        {
            get
            {
                lock (locker)
                {
                    return runningThreads;
                }
            }
            private set
            {
                lock (locker)
                {
                    runningThreads = value;
                }
            }
        }

        public bool Finished
        {
            get
            {
                lock (locker)
                {
                    return finished;
                }
            }
            set
            {
                lock (locker)
                {
                    finished = value;
                }
            }
        }

        public Producer(string id, PCQueue pcQueue, ConfigData configData, ILocationFileReader fileReader)
        {
            this.pcQueue = pcQueue;
            this.configData = configData;
            this.fileReader = fileReader;
            T = new Thread(Run);
            T.Start();
            RunningThreads++;
        }

        private void Run()
        {
            while (!Finished)
            {
                ConfigRecord configRecord = null;
                lock (configData)
                {
                    if (configData.NextRecord < configData.configRecords.Count)
                    {
                        configRecord = configData.configRecords[configData.NextRecord++];
                    }
                }

                if (configRecord != null)
                {
                    pcQueue.EnqueueItem(new Work(configRecord, fileReader));
                }
                Thread.Sleep(10); // Simulate work
            }
            RunningThreads--;
        }
    }
}
