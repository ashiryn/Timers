namespace FluffyVoid.Timers
{
    /// <summary>
    ///     Manager class for timers that is responsible for updating timers
    /// </summary>
    public class TimerManager
    {
        /// <summary>
        ///     Lock object for basic locking operations
        /// </summary>
        private readonly object _lockObject = new object();
        /// <summary>
        ///     Lock object for queue of timers to destroy
        /// </summary>
        private readonly object _queueLock = new object();
        /// <summary>
        ///     List of timers currently registered
        /// </summary>
        private readonly List<Timer> _timers;
        /// <summary>
        ///     List of timers queued to be destroyed
        /// </summary>
        private readonly Queue<Timer> _timersToDestroy;
        /// <summary>
        ///     Singleton instance member
        /// </summary>
        private static TimerManager? s_instance;
        /// <summary>
        ///     Instance property that creates the instance during the first call to the
        ///     TimerManager, otherwise the TimerManager is unallocated
        /// </summary>
        private static TimerManager Instance =>
            s_instance ??= new TimerManager();

        /// <summary>
        ///     Default constructor used to initialize the timer manager
        /// </summary>
        private TimerManager()
        {
            _timers          = new List<Timer>();
            _timersToDestroy = new Queue<Timer>();
        }

        /// <summary>
        ///     Adds a timer to be managed by the manager
        /// </summary>
        /// <param name="timer">The timer to add</param>
        public static void AddTimer(Timer timer)
        {
            lock (Instance._lockObject)
            {
                if (!Instance._timers.Contains(timer))
                {
                    Instance._timers.Add(timer);
                }
            }
        }
        /// <summary>
        ///     Removes a timer from the manager
        /// </summary>
        /// <param name="timer">The timer to remove</param>
        public static void RemoveTimer(Timer timer)
        {
            lock (Instance._queueLock)
            {
                timer.IsEnabled = false;
                Instance._timersToDestroy.Enqueue(timer);
            }
        }
        /// <summary>
        ///     Resets the singleton instance for reinitialization
        /// </summary>
        public static void Reset()
        {
            s_instance = null;
        }
        /// <summary>
        ///     Updates all active timers within the manager
        /// </summary>
        /// <param name="deltaTime">The time since the last update call</param>
        public static void Update(float deltaTime)
        {
            IncrementTimers(deltaTime);
            lock (Instance._queueLock)
            {
                while (Instance._timersToDestroy.Any())
                {
                    Timer toRemove = Instance._timersToDestroy.Dequeue();
                    Instance._timers.Remove(toRemove);
                }
            }
        }

        /// <summary>
        ///     Helper function that iterates through the active timers and increments
        ///     their elapsed times, Ticking any that
        ///     qualify
        /// </summary>
        /// <param name="deltaTime">The time since the last update call</param>
        private static void IncrementTimers(float deltaTime)
        {
            Timer[] enabledTimers;
            lock (Instance._lockObject)
            {
                enabledTimers =
                    Instance._timers.Where(t => t.IsEnabled).ToArray();
            }

            foreach (Timer timer in enabledTimers)
            {
                timer.IncrementTime(deltaTime);
                if (timer.Elapsed < timer.Interval)
                {
                    continue;
                }

                float totalElapsed = timer.Elapsed;
                timer.DecrementTime(timer.Interval);
                timer.OnTimerTicked(new TimerTickedArgs(timer, totalElapsed));
            }
        }
    }
}
