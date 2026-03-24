using Heroes;

public class Program
{
    static void Main()
    {
        Heroes1 hero1 = new Heroes1("Luis", "Warrior", 20);
        Heroes1 hero2 = new Heroes1("Craig", "Warrior", 20);
        Heroes1 hero3 = new Heroes1("Papu", "Warrior", 20);

        Queue<Heroes1> Queue = new Queue<Heroes1>();
        Queue.Enqueue(hero1);
        Queue.Enqueue(hero2);
        Queue.Enqueue(hero3);

        Stack<string> History = new Stack<string>();

        for (int i = 0; i < 11; i++)
        {
            Heroes1 CurrenTHero = Queue.Dequeue();
            Console.WriteLine($"{CurrenTHero.Name} takes a turn!");
            string action = ($"{CurrenTHero.Name} ataccked for 5 damage");
            Console.WriteLine( action );    

            History.Push(action);
            Queue.Enqueue(CurrenTHero);

            Console.WriteLine("Press Enter to continue or type 'undo' to undo last action");
            string input = Console.ReadLine();
            if (input == "undo")
            {
                string popped = History.Pop();
                Console.WriteLine($"Undoing:{popped} ");
                
            }



        }
        Console.Write("Battle complete");



    }
}