namespace C_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> students = new List<string>();

            
            Dictionary<string, int> scores = new Dictionary<string, int>();

            bool running = true;

            while (running)
            {
               
                
                Console.WriteLine("1. student add");
                Console.WriteLine("2. student search");
                Console.WriteLine("3. score update");
                Console.WriteLine("4. show all students");
                Console.WriteLine("5. exit");
                Console.Write("choose an action: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    
                    Console.Write("enter name: ");
                    string name = Console.ReadLine();

                    Console.Write("enter score: ");
                    int score = int.Parse(Console.ReadLine());

                    if (scores.ContainsKey(name))
                    {
                        Console.WriteLine("student already exists!");
                    }
                    else
                    {
                        students.Add(name);
                        scores.Add(name, score);
                        Console.WriteLine("student added!");
                    }
                }
                else if (choice == "2")
                {
                    
                    Console.Write("enter name: ");
                    string name = Console.ReadLine();

                    if (scores.ContainsKey(name))
                    {
                        Console.WriteLine(name + " score: " + scores[name]);
                    }
                    else
                    {
                        Console.WriteLine("student not found");
                    }
                }
                else if (choice == "3")
                {
                    
                    Console.Write("enter name: ");
                    string name = Console.ReadLine();

                    if (scores.ContainsKey(name))
                    {
                        Console.Write("enter new score: ");
                        int newScore = int.Parse(Console.ReadLine());

                        scores[name] = newScore;
                        Console.WriteLine("score updated!");
                    }
                    else
                    {
                        Console.WriteLine("student not found");
                    }
                }
                else if (choice == "4")
                {
                    
                    if (students.Count == 0)
                    {
                        Console.WriteLine("student list is empty");
                    }
                    else
                    {
                        Console.WriteLine(" All Students ");
                        foreach (string student in students)
                        {
                            Console.WriteLine(student + " - " + scores[student]);
                        }
                    }
                }
                else if (choice == "5")
                {
                    running = false;
                    Console.WriteLine("program finished.");
                }
                else
                {
                    Console.WriteLine(" please try again.");
                }
            }
        }
    }
}
