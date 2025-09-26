using System;
using System.Threading;
using System.Timers;

namespace Wekker
{
    internal class Program
    {
        private static System.Timers.Timer timer;
        private static int sluimerTijd = 10;
        private static bool knipperLichtActief = false;
        private static bool beepActief = false;
        
        delegate void WakeMethod();
        static WakeMethod wakeActions;

        public void StartWekker()
        {
            Console.WriteLine("****Wekker App****");
            ToonMenu();
            
            int input = LeesGeheelGetal();
            
            while (input != 5)
            {
                switch (input)
                {
                    case 0:
                        Console.WriteLine("Kies je timer in seconden");
                        int seconden = LeesGeheelGetal();
                        SetTimer(seconden);
                        Console.WriteLine($"Wekker ingesteld op {seconden} seconden");
                        break;
                    case 1:
                        Console.WriteLine("Kies je sluimertijd in seconden");
                        sluimerTijd = LeesGeheelGetal();
                        Console.WriteLine($"Sluimertijd ingesteld op {sluimerTijd} seconden");
                        break;
                    case 2:
                        knipperLichtActief = !knipperLichtActief;
                        Console.WriteLine(knipperLichtActief 
                            ? "Knipperlicht geactiveerd!" 
                            : "Knipperlicht gedeactiveerd!");
                        break;
                    case 3:
                        beepActief = !beepActief;
                        Console.WriteLine(beepActief 
                            ? "Beep feature geactiveerd!" 
                            : "Beep feature gedeactiveerd!");
                        break;
                    case 4:
                        Console.WriteLine("Wekker Start!");
                        Start();
                        break;
                    default:
                        Console.WriteLine("Ongeldige keuze, probeer opnieuw.");
                        break;
                }
                
                ToonMenu();
                input = LeesGeheelGetal();
            }
            
            Console.WriteLine("Programma wordt afgesloten. Tot ziens!");
        }

        private void ToonMenu()
        {
            Console.WriteLine("\nMaak je keuze:");
            Console.WriteLine("0: Wekker tijd wijzigen");
            Console.WriteLine("1: Wijzig sluimertijd");
            Console.WriteLine("2: knipperlicht activeren/deactiveren");
            Console.WriteLine("3: Beep functie activeren/deactiveren");
            Console.WriteLine("4: Start Wekker");
            Console.WriteLine("5: Exit programma");
        }

        private int LeesGeheelGetal()
        {
            string input = Console.ReadLine();
            int getal;
            while (!int.TryParse(input, out getal))
            {
                Console.WriteLine("Ongeldige invoer. Voer een geheel getal in:");
                input = Console.ReadLine();
            }
            return getal;
        }

        public void Start()
        {
            if (timer == null)
            {
                Console.WriteLine("Stel eerst een wektijd in met optie 0.");
                return;
            }
            
            timer.Elapsed += OnTimerElapsed;
            timer.AutoReset = false;
            timer.Enabled = true;
            
            Console.WriteLine("Wekker is actief. Druk op een toets om terug te keren naar het menu.");
            Console.ReadKey();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine("\n**** TIJD IS OM! WAKKER WORDEN! ****");
            
            if (knipperLichtActief)
            {
                KnipperLicht();
            }
            
            if (beepActief)
            {
                Beep(true);
            }
            
            Console.WriteLine("Druk op 'S' om te sluimeren of een andere toets om te stoppen.");
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.S)
            {
                Console.WriteLine($"Sluimeren voor {sluimerTijd} seconden...");
                timer.Interval = sluimerTijd * 1000;
                timer.Start();
            }
            else
            {
                Console.WriteLine("Wekker gestopt.");
            }
        }

        public static void SetTimer(int input) 
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
            
            timer = new System.Timers.Timer(input * 1000);
        }

        private void KnipperLicht()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Clear();
                Thread.Sleep(300);
                
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Clear();
                Thread.Sleep(300);
            }
            
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine("****Wekker App****");
        }

        public void Beep(bool actief)
        {
            if (actief)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Beep(800, 500);
                    Thread.Sleep(200);
                }
            }
        }

        static void Main(string[] args)
        {
            Program program = new Program();
            program.StartWekker();
        }
    }
}
