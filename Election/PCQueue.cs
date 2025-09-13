using System;
using System.Collections.Generic;
using System.Threading;

namespace AirMonitors
{
    public class PCQueue
    {
        private Queue<Work> queue = new Queue<Work>(); // Queue to hold work items
        public int Capacity { get; } // Capacity of the queue
        public bool Active { get; set; } // Indicates whether the queue is active

        public PCQueue(int capacity)
        {
            this.Capacity = Math.Max(capacity, 0); // Ensure non-negative capacity
            this.Active = true; // Initially active
        }

        public void EnqueueItem(Work item)
        {
            lock (this)
            {
                // Wait while the queue is full and it's still active
                while (Active && Capacity != 0 && queue.Count == Capacity)
                {
                    Monitor.Wait(this);
                }

                // Add item to the queue if it's active
                if (Active)
                {
                    queue.Enqueue(item);
                    Monitor.PulseAll(this); // Notify any waiting threads
                }
            }
        }

        public Work DequeueItem()
        {
            Work item = null;
            lock (this)
            {
                // Wait while the queue is empty and it's still active
                while (Active && queue.Count == 0)
                {
                    Monitor.Wait(this);
                }

                // Remove item from the queue if it's active
                if (Active && queue.Count > 0)
                {
                    item = queue.Dequeue();
                    Monitor.PulseAll(this); // Notify any waiting threads
                }
            }
            return item;
        }

        public void Shutdown()
        {
            lock (this)
            {
                Active = false; // Deactivate the queue
                Monitor.PulseAll(this); // Notify all waiting threads to prevent deadlock
            }
        }
    }
}
