using System.Runtime.CompilerServices;

public class ProducerConsumerExperiment
{
    private const int BufferSIze = 4; //grandezza della tavola in cui mettere i piatti con il cibo
    
    private const int NProducers = 2; 

    private const int NConsumers = 2;

    private const int NumeroRichieste = 20; // numero massimo di richieste

    private const int stopExecution = -1; // far terminare l'esecuzione del software, in quanto altrimenti tutti i consumer e i producers continueranno all'infinito a fare il loro lavoro



    public void Run()
    {
        // mi serve una struttura dati per posizionari i prodotti creati e consumati

        Queue<int> buffer = new();

        var spaziDisponibili = new SemaphoreSlim(BufferSIze, BufferSIze); //semaforo per i produttori
        var elementiDisponibili = new SemaphoreSlim(0, BufferSIze); //semaforo per i consumatori

        var accessoTavola = new SemaphoreSlim(1, 1); //acceesso alla tavola in maniera mutualmente esclusiva

        Thread[] produttori = new Thread[NProducers];
        Thread[] consumatori = new Thread[NConsumers];

        int nextId = 0;
        int articoliConsumati = 0; // numero totale di articoli consumati durante l'esecuzione fino allo stopExecution
        int articoliProdotti = 0;// numero totale di articoli prodotti durante l'esecuzione fino allo stopExecution


        // attendo con il main Thread che tutti i produttori terminino la loro esecuzione
        foreach(Thread produttore in produttori)
        {
            produttore.Join();
        }
        
        // gestibile piu facilmente solo con le join(), ma in questo modo ha una garanzia maggiore
        // Ogni consumatore deve ricevere il proprio stop altrimenti andrebbe in attesa all'infinito
        for(int i = 0; i <NConsumers; i++)
        {
            spaziDisponibili.Wait();

            accessoTavola.Wait();

            try
            {
                buffer.Enqueue(ExecutionStop);
                Console.WriteLine("MAIN THRERAD: ho inserito una guardia/sentinella");

            }
            finally
            {
                accessoTavola.Release();
            }

            // risveglio un consumatore che attende un elemento da consumare
            elementiDisponibili.Release();
        }


        //Attendo terminazione dei consumatori e dei produttori
        foreach(Thread consumatore in consumatori)
        {
            consumatore.Join();
        }

        



        for (int i = 0; i < NProducers; i++)
        {
            int id = i + 1;
            produttori[i] = new Thread(() => MakeSomeProduct(
                id,
                buffer,
                spaziDisponibili,
                elementiDisponibili,
                accessoTavola,
                ref nextId // passaggio per riferimento (in memoria), anziche per copia
            ));
            produttori[i].Start();
        }

        

        
        for (int i = 0; i < NConsumers; i++)
        {
            int id = i +1;
            consumatori[i] = new Thread(() => ConsumeSomeProduct(
                id,
                buffer,
                spaziDisponibili,
                elementiDisponibili,
                accessoTavola,
                ref nextId // passaggio per riferimento (in memoria), anziche per copia
            ));
            consumatori[i].Start();
        }
    

        
        //TODO: implementazioni dei metodi per produrre e per consumare
        private void ConsumeSomeProduct(int consumerId)
        {
            //Per sempre, finché non viene killato o fermato per altri motivi di sincornizzazione
            while (true)
            {
                int foodItem = Interlocked.Increment(ref nextId);    // per evitare il fatto che piu thread  possano creare item identici, devo garantire l'unicità

                spaziDisponibili.Wait();


                try
                {
                    try
                    {
                        accessoTavola.Wait();// se ho questo permesso di accedere alla tavola occupero un posto alla tavola
                        buffer.Enqueue();// aggiungo un alemeto alla mia coda di produzione (tavola)
                        Console.WriteLine($"ConsumerId: {consumerId}, Item: {foodItem}, Buffer count: {buffer.Count}");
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
                //Segnalare che è possibile d'ora in poi poter accedere a nuovi foodItem ai consumatori
                elementiDisponibili.Release();
                Thread.Sleep(Random.Shared.Next(100, 500));
            
        }

        void MakeSomeProduct(int producerId)
            {
            // i corrisponde all'id del thread corrente
                for (int i = 1; i <= NProducers; i++)
                {
                    produttori[i] = new Thread(() => MakeSomeProduct(i));
                    produttori[i].Start();
                }

                // i corrisponde all'id del thread corrente
                for (int i = 1; i <= NConsumers; i++)
                {
                    consumatori[i] = new Thread(() => ConsumeSomeProduct(i));
                    consumatori[i].Start();
                }

                foreach(Thread produttore in produttori)
                {
                    produttore.Join();
                }

                foreach(Thread consumatore in consumatori)
                {
                    consumatore.Join();
                }

            }

       

        }   

        private async Task ConsumeSomeProduct(int id, Queue<int> buffer, SemaphoreSlim spaziDisponibili, SemaphoreSlim elementiDisponibili, SemaphoreSlim accessoTavola,  ref int articoliConsumati)
        {
            // voglio sempre consumare finché posso
            while (true)
            {
                // evita di accedere alla coda quando è vuota
                elementiDisponibili.Wait();
                int item;
                // rendo mutualmente esclusivo l'accesso alla tavola
                accessoTavola.Wait();

                // tentare di prelevare dalla cosa (tavola) un elemento (numero)
                try
                {
                    item = buffer.Dequeue();
                    Console.WriteLine($"Consumato elemento: {item} dal consumerId: {id}");
                }
                finally
                {
                    // rilascio l'accesso alla tavola dopo aver consumato
                    accessoTavola.Release();
                    
                }
                // rilascio semaforo dopo aver eventualmente consumato
                spaziDisponibili.Release();
                Thread.Sleep(Random.Shared.Next(100, 250)); // i consumer aspetterando tempi diversi
                Interlocked.Increment(ref nextId);
                Console.WriteLine($"consumerId:{id}, termina");

                if (item == stopExecution)
                {
                    Console.WriteLine($"ConsumerId: {id}, termino");
                    return;
                }

                Thread.Sleep(Random.Shared.Next(100, 250)); // i consumer aspetterando tempi diversi
                Interlocked.Increment(ref nextId);
                Console.WriteLine($"consumerId:{id}, termina");


            
            }

                
                    
         }

  
}



