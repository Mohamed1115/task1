namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            List<int> nume = new List<int> { 1, 2, 3, 4, 5};
            bool z = true;
            do
            {
                Console.WriteLine("=====================================");
                Console.WriteLine("== P - Print numbers               ==");
                Console.WriteLine("== A - Add a number                ==");
                Console.WriteLine("== M - Display mean of the numbers ==");
                Console.WriteLine("== S - Display the smallest number ==");
                Console.WriteLine("== L - Display the largest number  ==");
                Console.WriteLine("== Q - Quit                        ==");
                Console.WriteLine("=====================================");
                //char x = Console.ReadLine();
                string x = Console.ReadLine();
                x = x.ToLower();
                switch (x)
                {
                    case "p":
                        Console.Write("Numbers is = ");
                        for (int i =0; i < nume.Count; i++)
                        {                      
                            Console.Write(nume[i]+",");                            
                        }
                        Console.WriteLine();
                        break;
                    case "a":
                        //list = new int[] {Convert.ToInt32(Console.ReadLine())};
                        Console.Write("Add Number: ");
                        int n = Convert.ToInt32(Console.ReadLine());
                        nume.Add(n);
                        break;
                    case "m":
                        if (nume.Count == 0) {
                            Console.WriteLine("Unable to calculate the mean - no data");
                            break;
                        }
                        float sume = 0;
                        float avg = 0;
                        for (int i = 0; i < nume.Count; i++)
                        {
                            sume += nume[i];
                        }
                        avg = sume / nume.Count;
                        Console.WriteLine($"The Average is= {avg}");
                        break;
                    case "s":
                        if (nume.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - no data");
                            break;
                        }
                        int min = nume[0];
                        for (int i = 0; i < nume.Count; i++)
                        {
                            //min = nume[i];
                            if (min > nume[i])
                            {
                                min = nume[i];
                            }
                            
                        }
                        Console.WriteLine($"The Smallest Number Is : {min}");

                        break;
                    case "l":
                        if (nume.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - no data");
                            break;
                        }
                        int max = nume[0];
                        for (int i = 0; i < nume.Count; i++)
                        {
                            //min = nume[i];
                            if (max < nume[i])
                            {
                                max = nume[i];
                            }

                        }
                        Console.WriteLine($"The Smallest Number Is : {max}");

                        break;
                    case "q":
                        z = false;
                        break;
                    default:
                        Console.WriteLine("Choose letter frome the list");
                        break;
                    
                }


            } while (z);
        }
    }
}
