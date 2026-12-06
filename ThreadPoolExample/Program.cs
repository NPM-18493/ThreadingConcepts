using System.Diagnostics;

Console.WriteLine("Main thread Id: {0}, Is thread in Pool: {1}", Environment.CurrentManagedThreadId, Thread.CurrentThread.IsThreadPoolThread);

var customThread = new Thread(() =>
{
    Console.WriteLine("Custom Thread Id: {0}, Is thread in Pool: {1}", Thread.CurrentThread.ManagedThreadId, Thread.CurrentThread.IsThreadPoolThread);
});

customThread.Start();
customThread.Join(); // Blocks calling thread until thread represented by this instance terminates

// ThreadPool can be used with the help of Task.Run

await Task.Run(() =>
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Task.Run thread Id: {0}, Is thread in Pool: {1}", Thread.CurrentThread.ManagedThreadId, Thread.CurrentThread.IsThreadPoolThread);
}); 