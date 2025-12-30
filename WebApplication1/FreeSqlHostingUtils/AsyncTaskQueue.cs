using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Permissions;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using System.Reflection;

namespace FreeSqlHostingUtils
{
    /// <summary>
    /// 异步任务队列
    /// </summary>
    public class AsyncTaskQueue: IDisposable
    {
        /// <summary>
        /// 私有属性：当前Log
        /// </summary>
        private static ILog Logger { get; set; }
        = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);
        /// <summary>
        /// 私有属性：维系线程循环的信号灯
        /// </summary>
        private bool IsDisposed { get; set; }
        /// <summary>
        /// 私有属性：可等待的任务的队列
        /// </summary>
        public ConcurrentQueue<AwaitableTask> LocalQueue { get; }
        = new ConcurrentQueue<AwaitableTask>();
        /// <summary>
        /// 私有属性：内部运行队列线程
        /// </summary>
        private Thread LocalThread { get; set; }
        /// <summary>
        /// 私有属性：自动复位事件
        /// </summary>
        private AutoResetEvent LocalAutoResetEvent { get; set; }

        /// <summary>
        /// 构造函数:异步任务队列
        /// </summary>
        public AsyncTaskQueue()
        {
            //初始化自动复位事件
            LocalAutoResetEvent = new AutoResetEvent(false);
            //初始化运行线程
            LocalThread = new Thread(InternalRuning)
            { IsBackground = true };
            //运行线程
            LocalThread.Start();
        }
        /// <summary>
        /// 内部运行方法
        /// </summary>
        private void InternalRuning()
        {
            while (!IsDisposed)
            {
                
                //当线程队列为0时，等待线程信号
                if (LocalQueue.Count == 0)
                {
                    
                    LocalAutoResetEvent.WaitOne();
                }
                //运行可等待任务
                while (TryGetNextTask(out var task))
                {
                    
                    //如果任务已取消，continue
                    if (task.IsCancel) continue;
                    //根据是否单线程开启线程
                    if (UseSingleThread)
                    {
                        //同步队列
                        task.RunSynchronously();
                    }
                    else
                    {
                        //异步队列
                        task.Start();
                    }
                }
            }
        }
        private bool TryGetNextTask(out AwaitableTask task)
        {
            task = null;
            while (LocalQueue.Count > 0)
            {
                if (LocalQueue.TryDequeue(out task) && (!AutoCancelPreviousTask || LocalQueue.Count == 0)) return true;
                task.Cancel();
            }
            return false;
        }

        private AwaitableTask PenddingTask(AwaitableTask task)
        {
            lock (LocalQueue)
            {
                Debug.Assert(task != null);
                LocalQueue.Enqueue(task);
                LocalAutoResetEvent.Set();
            }
            return task;
        }



        /// <summary>
        /// 是否使用单线程完成任务.
        /// </summary>
        public bool UseSingleThread { get; set; } = true;

        /// <summary>
        /// 自动取消以前的任务。
        /// </summary>
        public bool AutoCancelPreviousTask { get; set; } = false;

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public AwaitableTask Run(Action action)
        => PenddingTask(new AwaitableTask(new Task(action, new CancellationToken(false))));

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="function"></param>
        /// <returns></returns>
        public AwaitableTask<TResult> Run<TResult>(Func<TResult> function)
        => (AwaitableTask<TResult>)PenddingTask(new AwaitableTask<TResult>(new Task<TResult>(function)));


        /// <summary>
        /// 释放内存
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        /// <summary>
        /// 避免多次的释放执行
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (IsDisposed) return;
            if (disposing)
            {
                LocalAutoResetEvent.Dispose();
            }
            LocalThread = null;
            LocalAutoResetEvent = null;
            IsDisposed = true;
        }


        /// <summary>
        /// 析构函数：异步任务队列
        /// </summary>
        ~AsyncTaskQueue() => Dispose(false);
    }
    /// <summary>
    /// 可等待的任务
    /// </summary>
    public class AwaitableTask
    {

        private readonly Task _task;

        /// <summary>
        /// 初始化可等待的任务。
        /// </summary>
        /// <param name="task"></param>
        public AwaitableTask(Task task) => _task = task;

        /// <summary>
        /// 任务的Id
        /// </summary>
        public int TaskId => _task.Id;

        /// <summary>
        /// 任务是否取消
        /// </summary>
        public bool IsCancel { get; private set; }

        /// <summary>
        /// 开始任务
        /// </summary>
        public void Start() => _task.Start();

        /// <summary>
        /// 同步执行开始任务
        /// </summary>
        public void RunSynchronously() => _task.RunSynchronously();

        /// <summary>
        /// 取消任务
        /// </summary>
        public void Cancel() => IsCancel = true;

        /// <summary>
        /// 获取任务等待器
        /// </summary>
        /// <returns></returns>
        public TaskAwaiter GetAwaiter() => new TaskAwaiter(this);

        /// <summary>
        /// 提供等待异步任务完成的对象
        /// </summary>
        [HostProtection(SecurityAction.LinkDemand, ExternalThreading = true, Synchronization = true)]
        public struct TaskAwaiter : INotifyCompletion
        {
            private readonly AwaitableTask _task;

            /// <summary>
            /// 任务等待器
            /// </summary>
            /// <param name="awaitableTask"></param>
            public TaskAwaiter(AwaitableTask awaitableTask) => _task = awaitableTask;

            /// <summary>
            /// 任务是否完成.
            /// </summary>
            public bool IsCompleted => _task._task.IsCompleted;

            /// <inheritdoc />
            public void OnCompleted(Action continuation)
            {
                var This = this;
                _task._task.ContinueWith(t =>
                {
                    if (!This._task.IsCancel) continuation?.Invoke();
                });
            }
            /// <summary>
            /// 获取任务结果
            /// </summary>
            public void GetResult() => _task._task.Wait();
        }
    }
    /// <summary>
    /// 可等待的任务
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    public class AwaitableTask<TResult> : AwaitableTask
    {
        /// <summary>
        /// 初始化可等待的任务
        /// </summary>
        /// <param name="task">需要执行的任务</param>
        public AwaitableTask(Task<TResult> task) : base(task) => _task = task;


        private readonly Task<TResult> _task;

        /// <summary>
        /// 获取任务等待器
        /// </summary>
        /// <returns></returns>
        public new TaskAwaiter GetAwaiter() => new TaskAwaiter(this);

        /// <summary>
        /// 任务等待器
        /// </summary>
        [HostProtection(SecurityAction.LinkDemand, ExternalThreading = true, Synchronization = true)]
        public new struct TaskAwaiter : INotifyCompletion
        {
            private readonly AwaitableTask<TResult> _task;

            /// <summary>
            /// 初始化任务等待器
            /// </summary>
            /// <param name="awaitableTask"></param>
            public TaskAwaiter(AwaitableTask<TResult> awaitableTask) => _task = awaitableTask;

            /// <summary>
            /// 任务是否已完成。
            /// </summary>
            public bool IsCompleted => _task._task.IsCompleted;

            /// <summary>
            /// 计划实例完成时调用的延续操作
            /// </summary>
            /// <param name="continuation"></param>
            public void OnCompleted(Action continuation)
            {
                var This = this;
                _task._task.ContinueWith(t =>
                {
                    if (!This._task.IsCancel) continuation?.Invoke();
                });
            }

            /// <summary>
            /// 获取任务结果。
            /// </summary>
            /// <returns></returns>
            public TResult GetResult() => _task._task.Result;
        }
    }
}
