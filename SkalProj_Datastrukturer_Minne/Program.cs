using System;
using System.Diagnostics;

namespace SkalProj_Datastrukturer_Minne
{
    class Program
    {
        /// <summary>
        /// The main method, vill handle the menues for the program
        /// </summary>
        /// <param name="args"></param>
        static void Main()
        {

            while (true)
            {
                Console.WriteLine("Please navigate through the menu by inputting the number \n(1, 2, 3 ,4, 5, 0) of your choice"
                    + "\n1. Examine a List"
                    + "\n2. Examine a Queue"
                    + "\n3. Examine a Stack"
                    + "\n4. CheckParenthesis"
                    + "\n5. Reverse Text"
                    + "\n0. Exit the application");
                char input = ' '; //Creates the character input to be used with the switch-case below.
                try
                {
                    input = Console.ReadLine()![0]; //Tries to set input to the first char in an input line
                }
                catch (IndexOutOfRangeException) //If the input line is empty, we ask the users for some input.
                {
                    Console.Clear();
                    Console.WriteLine("Please enter some input!");
                }
                switch (input)
                {
                    case '1':
                        ExamineList();
                        break;
                    case '2':
                        ExamineQueue();
                        break;
                    case '3':
                        ExamineStack();
                        break;
                    case '4':
                        CheckParanthesis();
                        break;
                    case '5':
                        ReverseText();
                        break;
                    /*
                     * Extend the menu to include the recursive 
                     * and iterative exercises.
                     */
                    case '0':
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please enter some valid input (0, 1, 2, 3, 4, 5)");
                        break;
                }
            }
        }
        /// <summary>
        /// Examines the datastructure List
        /// </summary>
        static void ExamineList()
        {

            List<string> theList = new List<string>();
            while (true)
            {

                Console.WriteLine("To add or delete a name to the list, enter: +<name> or -<name>. To exit, type: exit. ");
                string input = Console.ReadLine();

                if (input == "exit")
                {
                    // Tillbaka till huvudmenyn
                    return;
                }

                // Kontrollerar om input är tom eller bara mellanslag
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter a valid text input: ");
                    continue;
                }

                // Plockar ut första tecknet i inmatningen (+ eller -)
                char nav = input[0];
                // Hämtar resten av texten efter första tecknet, dvs namnet som ska läggas till eller tas bort
                string value = input.Length > 1 ? input.Substring(1) : "";

                switch (nav)
                {
                    case '+':
                        theList.Add(value);
                        Console.WriteLine($"Added: {value}");
                        Console.WriteLine($"Count: {theList.Count}, Capacity: {theList.Capacity}");
                        break;

                    case '-':
                        theList.Remove(value);
                        Console.WriteLine($"Deleted: {value}");
                        Console.WriteLine($"Count: {theList.Count}, Capacity: {theList.Capacity}");
                        break;
                    default:
                        Console.WriteLine("Start your input with + or -");
                        break;

                }

            }

            /* 
            2.När ökar listans kapacitet? (Alltså den underliggande arrayens storlek) 
            - Listans storlek/kapacitet ökar först när listan behöver mer plats än den har

            3.Med hur mycket ökar kapaciteten? 
            - Dubbelt

            4.Varför ökar inte listans kapacitet i samma takt som element läggs till? 
            - Eftersom då skulle den underliggande arrayen kopieras om hela tiden. Listan växer istället i större block. 
            
            5.Minskar kapaciteten när element tas bort ur listan? 
            - Nej, den underliggande arrayen ligger kvar för att undvika allokeringar

            6.När är det då fördelaktigt att använda en egendefinierad array istället för en lista?  
            - När man vet den exakta storleken och man vet om att man inte kommer lägga till eller ta bort element.
            */


            /*
             * Loop this method untill the user inputs something to exit to main menue.
             * Create a switch statement with cases '+' and '-'
             * '+': Add the rest of the input to the list (The user could write +Adam and "Adam" would be added to the list)
             * '-': Remove the rest of the input from the list (The user could write -Adam and "Adam" would be removed from the list)
             * In both cases, look at the count and capacity of the list
             * As a default case, tell them to use only + or -
             * Below you can see some inspirational code to begin working.
            */

            //List<string> theList = new List<string>();
            //string input = Console.ReadLine();
            //char nav = input[0];
            //string value = input.substring(1);

            //switch(nav){...}
        }

        /// <summary>
        /// Examines the datastructure Queue
        /// </summary>
        static void ExamineQueue()
        {
            Queue<string> queue = new Queue<string>();
            while (true)
            {

                Console.WriteLine("Add or delete a person in the queue, to add enter: +<name>. To delete enter: -<name>. To exit, type: exit. ");
                string input = Console.ReadLine();

                if (input == "exit")
                {
                    // Tillbaka till huvudmenyn
                    return;
                }

                char nav = input[0];
                string value = input.Length > 1 ? input.Substring(1).Trim() : ""; // Tar bort mellanslag före och efter namnet

                switch (nav)
                {
                    case '+':
                        queue.Enqueue(value);
                        Console.WriteLine($"Enqueue: {value}");
                        break;

                    case '-':
                        if (queue.Count > 0)
                        {
                            string dequeueString = queue.Dequeue();
                            Console.WriteLine($"Dequeue: {dequeueString}");
                        }
                        else
                        {
                            Console.WriteLine("Empty queue");
                        }
                        break;
                    default:
                        Console.WriteLine("Start your input with + or -");
                        break;

                }
                Console.WriteLine("The queue at Ica: ");
                foreach (var person in queue) // Skriver ut listan
                {
                    Console.Write(person + " " + "|" + " ");

                }
                Console.WriteLine();

            }
            /*
             * Loop this method untill the user inputs something to exit to main menue.
             * Create a switch with cases to enqueue items or dequeue items
             * Make sure to look at the queue after Enqueueing and Dequeueing to see how it behaves
            */

            // ReverseText-metod
        }

        static void ReverseText()
        {
            Console.WriteLine("Enter a text of choice: ");
            string input = Console.ReadLine();

            Stack<char> charStack = new Stack<char>(); // tom stack för char

            foreach (char c in input) // lägger till varje tecken i stacken
            {
                charStack.Push(c); // push tecken till stacken
            }
            string reversedText = ""; // tom sträng för omvänd text
            while (charStack.Count > 0) // så länge stacken inte är tom
            {
                reversedText += charStack.Pop(); // plocka (pop) tecken från stacken
            }
            Console.WriteLine($"Reversed text: {reversedText}");
        }

        /// <summary>
        /// Examines the datastructure Stack
        /// </summary>
        static void ExamineStack()
        {
            Stack<string> stack = new Stack<string>();

            while (true)
            {
                Console.WriteLine("Push or Pop a person in the stack, to push enter: +<name>, to pop enter: -<name>. To exit, type: exit. ");
                string input = Console.ReadLine();

                if (input == "exit")
                {
                    return;
                }

                char nav = input[0];
                string value = input.Length > 1 ? input.Substring(1).Trim() : "";

                switch (nav)
                {
                    case '+':
                        stack.Push(value);
                        Console.WriteLine($"Pushed: {value}");
                        break;

                    case '-':
                        if (stack.Count > 0)
                        {
                            string popString = stack.Pop();
                            Console.WriteLine($"Popped: {popString}");
                        }
                        else
                        {
                            Console.WriteLine("Empty stack");
                        }
                        break;
                    default:
                        Console.WriteLine("Start your input with + or -");
                        break;

                }
                Console.WriteLine("The stack at Ica: ");
                foreach (var person in stack) // Skriver ut listan
                {
                    Console.WriteLine(person + " ");

                }
                Console.WriteLine();
            }
            /*
             * Loop this method until the user inputs something to exit to main menue.
             * Create a switch with cases to push or pop items
             * Make sure to look at the stack after pushing and and poping to see how it behaves
            */
        }


        static void CheckParanthesis()
        {

            while (true)
            {
                Stack<char> stack = new Stack<char>();
                bool isIncorrect = false;

                Console.WriteLine("Enter paranthesis --> ([{}]) <-- to se if they matches: ");
                string input = Console.ReadLine();

                foreach (char c in input) // För varj tecken i input strängen --> ([{}])
                {
                    if (c == '(' || c == '{' || c == '[') // Om tecknen är..
                    {
                        stack.Push(c); // Lägg till tecknet i stacken
                    }
                    else if (c == ')' || c == '}' || c == ']') // Om tecknen är..
                    {
                        if (stack.Count == 0) // Om stacken är tom
                        {
                            isIncorrect = true;
                            break;
                        }

                        char lastPop = stack.Pop();
                        if ((c == ')' && lastPop != '(') ||
                            (c == '}' && lastPop != '{') ||
                            (c == ']' && lastPop != '['))
                        {
                            isIncorrect = true;
                            break;

                        }
                    }
                }

                if (isIncorrect || stack.Count > 0)
                {
                    Console.WriteLine("Incorrect paranthesis");
                }
                else
                {
                    Console.WriteLine("Correct paranthesis");
                }

                Console.WriteLine("Do you want to check another paranthesis? (y/n)");
                string answer = Console.ReadLine();
                if (answer.ToLower() != "y")
                    break;
            }

        }
    }
}

