namespace ThreadDemo.Domain;

public class ThreadExperiments
{

    public void RunSequential()
    {
        Work("A");
        Work("B");
    }

    public void RunThreads()
    {
        // Lambda function to assign a certain work to a thread in his costructor
        Thread thread1 = new Thread(() => Work("A"));
        Thread thread2 = new Thread(() => Work("B"));
        Console.WriteLine("Starting threads ....");

        thread1.Start();
        Thread.Sleep(50); 
        thread2.Start();

        Console.WriteLine("This line is written by the main thread");
        
        thread1.Join(); //waiting thread to finish
        thread2.Join();

        Console.WriteLine("All finished");
    }

    public void ShowThreadProperties()
    {
        Thread thread = Thread.CurrentThread;
        Console.WriteLine($"Thread ID: {thread.ManagedThreadId}");
        Console.WriteLine($"Thread Name: {thread.Name}");
        Console.WriteLine($"Thread Priority: {thread.Priority}");
        Console.WriteLine($"Is Background Thread: {thread.IsBackground}");
    }

    // Avere una risorsa condivisa su cui più thread devono agire,, può essere pericoloso
    //In quanto potrebbero esserci problemi sull'aggiornamento della variabile condivisa
    //1° test: i thread contano sulla stessa variabile condivisa senza sincronizzazione
    //2° test: i thread contano sulla stessa variabile condivisa con sincronizzazione (lock)
    // il metodo ritorna una dupla (Wxpected, Actual)
    public (int Expected, int Actual) RunCounter(bool useLock, int iterations = 100_000)
    {
        int counter = 0;

        object gateLock = new object();

        void Increment()
        {
            for (int i = 0; i < iterations; i++)
            {
                if (useLock)
                {
                    lock(gateLock)
                    {
                        counter+=1;
                    }
                }
                else
                {
                    counter+=1;
                }
            }
        }

        Thread thread1 = new (Increment);
        Thread thread2 = new (Increment);

        thread1.Start();
        thread2.Start();

        thread1.Join(); 
        thread2.Join();

        return (iterations * 2, counter);
    }

    
    //Funzione per simulare un lavoro                                           
    private void Work(string name)
    {
        for(int i = 0; i <= 5; i++)
        {
            Console.WriteLine($"{name}; Thread: {Thread.CurrentThread.ManagedThreadId}; index {i}");
            Thread.Sleep(10);
        }
    }
}
                        