using System.Runtime.CompilerServices;


using System.Runtime.CompilerServices;

public class ProducerConsumerExperiment
{
    private const int BufferSize=4;//grandezza della tavola con i piatti
    private const int NProducers=2;
    private const int NConsumers=6;
    private const int NumeroRichieste=20;
    private const int stopExecution=-1;//

    public void Run()
    {
        //struttura dati utile
        Queue<int> buffer = new ();

        var spaziDisponibili = new SemaphoreSlim(BufferSize, BufferSize);
        var elementiDisponibili = new SemaphoreSlim(0, BufferSize);
        var accessoTavola = new SemaphoreSlim(1, 1);//acesso mutualmente esclusivo alla tavola de ciccio con un panino dai 7 cereali; non due , non tre, ma ben 5


        Thread[] producers = new Thread[NProducers];
        Thread[] consumers = new Thread[NConsumers];

        int nextId=0;
        int artiicoliProdotti=0;
        int articoliConsumati=0;

        
        for(int i=0; i<NConsumers; i++)
        {
            int id=i+1;
            consumers[i]=new Thread(()=> ConsumeSomeProduct(
                id,
                buffer,
                spaziDisponibili,
                elementiDisponibili,
                accessoTavola,
                ref nextId,
                ref articoliConsumati
                ));

            consumers[i].Start();
        }

        for(int i=0; i<NProducers; i++)
        {
            int id=i+1;
            producers[i]=new Thread(()=> ProduceSomeProduct(
                id,
                buffer,
                spaziDisponibili,
                elementiDisponibili,
                accessoTavola,
                ref nextId,
                ref artiicoliProdotti
                ));

            producers[i].Start();
        }


        foreach(Thread produttore in producers)
        {
            produttore.Join();
        }

        for(int i=0; i<NConsumers; i++)
        {
            spaziDisponibili.Wait();

            accessoTavola.Wait();

            try
            {
                buffer.Enqueue(stopExecution);
                Console.WriteLine("MAIN THREAD: ho inserito una guardioa/sentinella.");
            }
            finally
            {
                accessoTavola.Release();
            }
            elementiDisponibili.Release();
        }

        foreach(Thread consumatore in consumers)
        {
            consumatore.Join();
        }


        Console.WriteLine("RISULTATI FINALI: \n");
        Console.WriteLine($"Articoli prodotti: {artiicoliProdotti}");
        Console.WriteLine($"Articoli consumati: {articoliConsumati}");

    }   

    void ConsumeSomeProduct(int id, Queue<int> buffer, SemaphoreSlim spaziDisponibili, SemaphoreSlim elementiDisponibili, SemaphoreSlim accessoTavola, ref int nextId, ref int articoliConsumati)
    {
        //voglio sempre consumare finchè il thread non viene fermato o killato
        while(true)
        { 

            elementiDisponibili.Wait();
            //Rendo esclusivo l'acesso alla tavola
            accessoTavola.Wait();
            int item;
            //tentare di prelevare dalla tavola (coda) un elemento
            try
            {
                item=buffer.Dequeue();
                Console.WriteLine($"Consumato elemento: {item} dal consumerId: {id}");
            }
            finally
            {
                //rilscio l'accesso alla tavola dopo aver consumato
                accessoTavola.Release();
            }

            spaziDisponibili.Release();
            if (item == stopExecution)
            {
                Console.WriteLine($"ConsumerId: {id}, termino.");
                return;
            }
            Thread.Sleep(Random.Shared.Next(100, 250));
            Interlocked.Increment(ref articoliConsumati);

        }
    }

    void ProduceSomeProduct(int id, Queue<int> buffer, SemaphoreSlim spaziDisponibili, SemaphoreSlim elementiDisponibili, SemaphoreSlim accessoTavola, ref int nextId, ref int articoliProdotti)
    {
        //Finchè il thread non viene fermato o killato
        while(true)
        {
            int foodItem= Interlocked.Increment(ref nextId);

            if(foodItem > NumeroRichieste)
                break;

            spaziDisponibili.Wait();
            try{

                try{
                    accessoTavola.Wait();
                    buffer.Enqueue(foodItem);
                    Interlocked.Increment(ref nextId);
                    Console.WriteLine($"ProducerId: {id} produced foodItem: {foodItem}");
                    articoliProdotti++;
                }   
                finally
                {
                    accessoTavola.Release();
                }
            }
            catch
            {
                spaziDisponibili.Release();
            }

            elementiDisponibili.Release();
            Interlocked.Increment(ref articoliProdotti);
            Thread.Sleep(Random.Shared.Next(100, 250));
        }
    }
}      