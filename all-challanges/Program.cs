
using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;

char charSelection;
List<int> numrrange = new List<int>();
List<string> num = new List<string>();

do
{
    Console.WriteLine("=======================================");
    Console.WriteLine("please select one of the following characters");
    Console.WriteLine("A - Add numbers");
    Console.WriteLine("M - Display the mean of the numbers");
    Console.WriteLine("S - Display the smallest of the number");
    Console.WriteLine("L - Display the largest of the number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("P - display the numbers");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("O - sort the numbers Ascending");
    Console.WriteLine("R - sort the numbers descending");
    Console.WriteLine("Q - quit");
    Console.WriteLine("=======================================");

    charSelection = Convert.ToChar(Console.ReadLine().ToLower()); // Read user input and convert to Lower character

    if (!(charSelection >= 'a' && charSelection <= 'z')) // Check if the input is a valid character
    {
        Console.WriteLine($"You have not entered a character");
    }

    else
    {
        switch (charSelection)
        {


            // add number 
            case 'a':

                Console.WriteLine("please insert range numbers separated by space ");
                num.AddRange((Console.ReadLine()).Split(' '));
                numrrange = num.ConvertAll(Int32.Parse);
                Console.WriteLine($"the list length is {numrrange.Count}");
                List<int> duplication = new List<int>();
                List<int> cpdub = new List<int>(numrrange);
                for (int j = 0; j < numrrange.Count; j++)
                {
                    int temp = numrrange[j];
                    for (int i = 0; i < (cpdub.Count - 1); i++)
                    {
                        if (cpdub[i + 1] == temp)
                        {
                            duplication.Add(cpdub[i + 1]);  // I know that one statemet for if doesn't need curly braces but just for organization i added it 
                        }

                    }
                    cpdub.Remove(temp);


                }


                if (duplication.Count > 0)
                {
                    for (int i = 0; i < (duplication.Count); i++)
                    {
                        Console.WriteLine($" the duplicated number is {duplication[i]}");

                    }
                    numrrange.Clear();
                    num.Clear();
                    Console.WriteLine($"the list has been cleared ,kindly select A to add a second range");
                }
                else
                {
                    Console.WriteLine("the range of number has been added ");

                }


                break;
            //display the numbers
            case 'p':
                Console.WriteLine("You selected: Display the numbers");
                if (numrrange.Count == 0)
                    Console.WriteLine("you have to add number first");
                else
                {
                    Console.Write("[");
                    for (int i = 0; i < numrrange.Count; i++)
                    {

                        Console.Write($" {numrrange[i]}");

                    }
                    Console.WriteLine("]");
                    Console.Write("\n");
                }
                break;

            //Display the mean of the numbers
            case 'm':
                int total = 0;
                decimal mean = 0m;
                Console.WriteLine("You selected: Display the mean of the numbers");
                if (numrrange.Count != 0)
                {
                    for (int i = 0; i < numrrange.Count; i++)
                    {
                        total = total + numrrange[i];
                    }
                    mean = (decimal)total / numrrange.Count;
                    Console.WriteLine($"the mean is {mean:N}");

                }
                else
                {
                    Console.WriteLine("type number first before you calculate the mean");
                }
                break;


            //Display the smallest of the number
            case 's':
                Console.WriteLine("You selected: Display the smallest of the number");

                if (numrrange.Count == 0)
                {
                    Console.WriteLine("there no a list created yet ");
                }

                else if (numrrange.Count == 1)
                {
                    Console.WriteLine("there is only one item in the list");
                }
                else
                {
                    int min = numrrange[0];
                    for (int i = 0; i < (numrrange.Count - 1); i++)
                    {
                        if (numrrange[i + 1] < min)
                        {
                            min = numrrange[i + 1];
                        }
                    }
                    Console.WriteLine($"min is {min} ");
                }
                break;

            //sort the numbers ascending
            case 'o':
                Console.WriteLine("you selected sort the numbers acsending");
                List<int> cplistasc = new List<int>(numrrange);
                List<int> sortAsc = new List<int>(numrrange);
                Console.WriteLine($"soracsc count is {sortAsc.Count}");
                int mintemp = cplistasc[0];
                for (int j = 0; j < sortAsc.Count; j++)
                {
                    for (int i = 0; i < cplistasc.Count - 1; i++)
                    {
                        if (cplistasc[i + 1] < mintemp)
                        {
                            mintemp = cplistasc[i + 1];
                        }
                    }
                    sortAsc[j] = (mintemp);
                    cplistasc.Remove(mintemp);
                    if (cplistasc.Count != 0)
                        mintemp = cplistasc[0];
                }

                Console.Write("[");
                for (int i = 0; i < sortAsc.Count; i++)
                {

                    Console.Write($" {sortAsc[i]}");

                }
                Console.WriteLine("]");
                Console.Write("\n");
                break;

            //Display the largest of the number
            case 'l':
                Console.WriteLine("You selected: Display the largest of the number");

                if (numrrange.Count == 0)
                {
                    Console.WriteLine("there no a list created yet ");
                }

                else if (numrrange.Count == 1)
                {
                    Console.WriteLine("there is only one item in the list");
                }
                else
                {
                    int max = numrrange[0];
                    for (int i = 0; i < (numrrange.Count - 1); i++)
                    {
                        if (numrrange[i + 1] > max)
                        {
                            max = numrrange[i + 1];
                        }
                    }
                    Console.WriteLine($"max is {max} ");
                }
                break;

            // Sort the numbers descending"
            case 'r':
                Console.WriteLine("You selected: Sort the numbers descending");
                List<int> sortDsc = new List<int>(numrrange);//an empty list with the same length of the list added by the user 
                List<int> cpDsc = new List<int>(numrrange);// a copy of the list added by the user 
                int maxtemp = cpDsc[0];
                for (int j = 0; j < sortDsc.Count; j++)
                {
                    for (int i = 0; i < ((cpDsc.Count) - 1); i++)
                    {
                        if (cpDsc[i + 1] > maxtemp)
                        {
                            maxtemp = cpDsc[i + 1];
                        }
                    }
                    sortDsc[j] = maxtemp;
                    cpDsc.Remove(maxtemp);
                    if (cpDsc.Count != 0)
                        maxtemp = cpDsc[0];
                }
                Console.Write("[");
                for (int i = 0; i < sortDsc.Count; i++)
                {

                    Console.Write($" {sortDsc[i]}");

                }
                Console.WriteLine("]");
                Console.Write("\n");
                break;

            // find a number
            case 'f':
                int searchnumber = 0;
                List<int> foundnumber = new List<int>();
                Console.WriteLine("You selected: Find a number");
                Console.WriteLine("please enter the number you need to search for");
                searchnumber = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < numrrange.Count(); i++)
                {
                    if (numrrange[i] == searchnumber)
                        foundnumber.Add(i);
                }

                if (foundnumber.Count == 1)
                {
                    Console.WriteLine("the number was found only once");
                    Console.WriteLine($"the number {searchnumber} was found and its index is {foundnumber[0]}");
                }

                else if (foundnumber.Count > 1)
                {
                    Console.WriteLine("the number was found multiple times");
                    for (int i = 0; i < foundnumber.Count; i++)
                    {
                        Console.WriteLine($"the number {searchnumber} was found and its index is {foundnumber[i]}");
                    }
                }

                else
                {
                    Console.WriteLine("the number is not found");
                }


                break;
            case 'c':
                Console.WriteLine("You selected: Clear the whole list");
                numrrange.Clear();
                num.Clear();

                break;
            case 'q':
                Console.WriteLine("You selected: Quit");
                // Add your logic for quitting the application here
                break;

            default:
                Console.WriteLine("Invalid selection. Please try again.");
                break;
        }
    }
} while (charSelection != 'q'); // Continue the loop until the user selects 'q' to quit

