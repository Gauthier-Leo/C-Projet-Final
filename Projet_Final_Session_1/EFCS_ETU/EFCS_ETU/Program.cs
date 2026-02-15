

using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using TP3;

public class Program
{
    public const string POKEMONS_FILE = "File/pokemons.csv";
    public static string[] arrayTypes = { "Fire", "Water", "Grass", "Electric", "Psychic" };
    public static string[] arrayNatures = { "Brave", "Timid", "Docile", "Modest" };
    public const int QUIT = 0;
    public const int CAPTURE_POKEMON = 1;
    public const int DELETE_POKEMON = 2;
    public const int LIST_ALL_POKEMONS = 3;
    public const int ERASE_POKEMONS_BY_EXPERIENCE = 4;
    public const int ERASE_POKEMONS_BY_LEVEL = 5;
    public const int SORT_POKEMONS_BY_LEVEL = 6;
    public const int MIN_POKEMON_EXPERIENCE = 1000;
    public const int MAX_POKEMON_EXPERIENCE = 2000;
    public const int MIN_POKEMON_LEVEL = 0;
    public const int MAX_POKEMON_LEVEL = 100;
    public const string INVALID_VALUE_MESSAGE = "Invalid value, please retry : ";

    public static void Main(string[] args)
    {
        Pokemon[] allPokemons = ReadPokemonsFromFile(POKEMONS_FILE);
        int valueUser = 0;
        int lenghtOriginal = 0;
        int index = 0;
        // Console.WriteLine(newPokemon[Name]);
        do
        {
            Console.Clear();
            Console.WriteLine();
            ShowHeader();
            ShowMenuOptions();
            valueUser = ReadUserInputWithMaxAndMin(QUIT, SORT_POKEMONS_BY_LEVEL);

            if (valueUser == LIST_ALL_POKEMONS)
            {
                ListAllPokemons(allPokemons);
                ReturnHome();
            }
            else if (valueUser == CAPTURE_POKEMON)
            {
                Console.Clear();
                ShowMenuOptions();
                allPokemons = CapturePokemon(allPokemons);
            }
            else if (valueUser == DELETE_POKEMON)
            {
                Console.Clear();
                ShowMenuOptions();
                ListAllPokemons(allPokemons);
                Console.WriteLine("Enter pokemon index to delete: ");
                index = ReadUserInputWithMaxAndMin(0, allPokemons.Length - 1);
                allPokemons = RemovePokemon(allPokemons, index);
            }
            else if (valueUser == ERASE_POKEMONS_BY_EXPERIENCE)
            {


                int counter = 0;
                lenghtOriginal = allPokemons.Length;
                Console.Clear();
                ShowMenuOptions();
                ListAllPokemons(allPokemons);
                Console.WriteLine("Enter experience to delete");
                do
                {
                    if (counter > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(INVALID_VALUE_MESSAGE);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    int experience = ReadUserInputWithMaxAndMin(MIN_POKEMON_EXPERIENCE, MAX_POKEMON_EXPERIENCE);
                    allPokemons = RemovePokemonsByExperience(allPokemons, experience);
                    counter++;
                } while (lenghtOriginal == allPokemons.Length);

            }
            else if (valueUser == ERASE_POKEMONS_BY_LEVEL)
            {
                int counter = 0;
                lenghtOriginal = allPokemons.Length;
                Console.Clear();
                ShowMenuOptions();
                ListAllPokemons(allPokemons);
                Console.WriteLine("Enter level to delete");
                do
                {
                    if (counter > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(INVALID_VALUE_MESSAGE);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    int level = ReadUserInputWithMaxAndMin(MIN_POKEMON_LEVEL, MAX_POKEMON_LEVEL);
                    allPokemons = RemovePokemonsByLevel(allPokemons, level);
                    counter++;
                } while (lenghtOriginal == allPokemons.Length);

            }
            else if (valueUser == SORT_POKEMONS_BY_LEVEL)
            {
                Console.Clear();
                ShowMenuOptions();
                allPokemons = SortPokemonsByLevel(allPokemons);
                ListAllPokemons(allPokemons);
                ReturnHome();
            }

        } while (valueUser != QUIT);

        //TODO: Boucle de programme        
    }

    public static void ShowHeader()
    {
        int width = Console.WindowWidth;
        Console.ForegroundColor = ConsoleColor.Green;
        for(int i = 0; i < width; i++)
        {
            Console.Write('*');
        }
        Console.WriteLine();


        for (int i = 0; i < width - 10; i++)
        {
            Console.Write('*');
            if(i == width / 2 - 4)
            {
                Console.Write("My Pokedex");
                
            }
        }
       
       
       
        for (int i = 0; i < width; i++)
        {
            Console.Write('*');
        }
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();

    }

    public static void ShowMenuOptions()
    {
        Console.WriteLine("Menu Options");
        Console.WriteLine("============");
        Console.WriteLine();
        Console.WriteLine("0) Quit");
        Console.WriteLine("1) Capture a pokemon");
        Console.WriteLine("2) Remove a pokemon");
        Console.WriteLine("3) List all pokemon");
        Console.WriteLine("4) Erase pokemons by experience");
        Console.WriteLine("5) Erase pokemons by level");
        Console.WriteLine("6) Sort pokemons by level");
        Console.WriteLine();
        Console.WriteLine("Your choice: ");
        Console.SetCursorPosition(14, 16);



    }

    static int ReadUserInputWithMaxAndMin(int minNumber, int maxNumber)
    {
        int finalNumber = 0;
        bool isInputSuccess = false;



        do
        {

            isInputSuccess = int.TryParse(Console.ReadLine(), out finalNumber);
            if (!isInputSuccess || finalNumber < minNumber || finalNumber > maxNumber)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(INVALID_VALUE_MESSAGE);
                Console.ForegroundColor = ConsoleColor.White;


            }

        }
        while (!isInputSuccess || finalNumber < minNumber || finalNumber > maxNumber);




        return finalNumber;
    }

    public static string CheckIfEmptyString(string questionForUser)
    {
        string characterName = "";
        Console.Write(questionForUser);
        do
        {

            characterName = Console.ReadLine();
            if (characterName == "")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(INVALID_VALUE_MESSAGE);
                Console.ForegroundColor = ConsoleColor.White;
            }
        } while (characterName == "");
        return characterName;

    }

    public static void ListAllPokemons(Pokemon[] allPokemons)
    {
        int width = Console.WindowWidth / 5;
        int rowCounter = 1;


        Console.ForegroundColor = ConsoleColor.Blue;
        Console.SetCursorPosition(3, 17);
        Console.Write("Name");
        Console.SetCursorPosition(width, 17);
        Console.Write("Experience");
        Console.SetCursorPosition(width * 2, 17);
        Console.Write("Type");
        Console.SetCursorPosition(width * 3, 17);
        Console.Write("Level");
        Console.SetCursorPosition(width * 4, 17);
        Console.WriteLine("Nature");
        Console.ForegroundColor = ConsoleColor.White;
        for (int i = 0; i < allPokemons.Length; i++)
        {
            Pokemon pokemon = allPokemons[i];
            Console.Write($"{i}-");
            Console.SetCursorPosition(3, 17 + rowCounter);
            Console.Write(pokemon.Name);
            Console.SetCursorPosition(width, 17 + rowCounter);
            Console.Write(pokemon.Experience);
            Console.SetCursorPosition(width * 2, 17 + rowCounter);
            Console.Write(pokemon.Type);
            Console.SetCursorPosition(width * 3, 17 + rowCounter);
            Console.Write(pokemon.Level);
            Console.SetCursorPosition(width * 4, 17 + rowCounter);
            Console.WriteLine(pokemon.Nature);
            rowCounter++;
        }




    }

    public static void ReturnHome()
    {
        Console.Write("Press any key to return to main menu ...");
        Console.ReadKey();
    }


    private static Pokemon[] CapturePokemon(Pokemon[] arrayOriginal)
    {
        //TODO : Compléter
        
        
        Pokemon[] newArray = new Pokemon[arrayOriginal.Length + 1];
        Pokemon newPokemon = new Pokemon();
        Console.SetCursorPosition(0, 13);
        newPokemon.Name = CheckIfEmptyString("Enter Name: ");
        Console.Write("Enter Experience between 1000 and 2000: ");
        newPokemon.Experience = ReadUserInputWithMaxAndMin(MIN_POKEMON_EXPERIENCE, MAX_POKEMON_EXPERIENCE);
        Console.WriteLine();
        Console.Write($"Available types: 0-{arrayTypes[0]}, 1-{arrayTypes[1]}, 2-{arrayTypes[2]}, 3-{arrayTypes[3]}, 4-{arrayTypes[4]}: ");
        newPokemon.Type = ReadUserInputWithMaxAndMin(0, arrayTypes.Length - 1);
        Console.WriteLine();
        Console.Write("Enter level between : 0 and 100: ");
        newPokemon.Level = ReadUserInputWithMaxAndMin(MIN_POKEMON_LEVEL, MAX_POKEMON_LEVEL);
        Console.WriteLine();
        Console.Write($"Available natures: 0-{arrayNatures[0]}, 1-{arrayNatures[1]}, 2-{arrayNatures[2]}, 3-{arrayNatures[3]}: ");
        newPokemon.Nature = ReadUserInputWithMaxAndMin(0, arrayNatures.Length - 1);
        Console.WriteLine();
        //Retour temporaire afin que le code compile
        newArray = AddPokemonToArray(arrayOriginal, newPokemon);
        return newArray;

    }

    public static Pokemon[] AddPokemonToArray(Pokemon[] arrayOriginal, Pokemon pokemonToAdd)
    {
        Pokemon[] newArray = new Pokemon[arrayOriginal.Length + 1];
        for (int i = 0; i < newArray.Length; i++)
        {
            if (i < newArray.Length - 1)
            {
                newArray[i] = arrayOriginal[i];
            }
            else
            {
                newArray[i] = pokemonToAdd;
            }
        }
        return newArray;
    }

    public static Pokemon[] RemovePokemon(Pokemon[] arrayOriginal, int index)
    {
      

        if (index < 0 || index >= arrayOriginal.Length)
        {
            return arrayOriginal;
        }
        else
        {
            arrayOriginal = RemovePokemonByIndex(arrayOriginal, index);
            return arrayOriginal;
        }

    }

    public static Pokemon[] RemovePokemonsByExperience(Pokemon[] arrayOriginal, int experience)
    {
       
        int counter = arrayOriginal.Length - 1;

        if (arrayOriginal.Length > 0)
        {
            do
            {

                if (arrayOriginal[counter].Experience == experience)
                {
                    arrayOriginal = RemovePokemonByIndex(arrayOriginal, counter);
                }
                counter--;
            } while (counter >= 0);

        }

        return arrayOriginal;
    }

    public static Pokemon[] RemovePokemonsByLevel(Pokemon[] arrayOriginal, int level)
    {
        int counter = arrayOriginal.Length - 1;
     
        if (arrayOriginal.Length > 0)
        {
            do
            {

                if (arrayOriginal[counter].Level == level)
                {
                    arrayOriginal = RemovePokemonByIndex(arrayOriginal, counter);
                }
                counter--;
            } while (counter >= 0);

        }

        return arrayOriginal;
    }

    public static Pokemon[] RemovePokemonByIndex(Pokemon[] arrayOriginal, int indexToRemove)
    {
        Pokemon[] arrayRemoved = new Pokemon[arrayOriginal.Length - 1];
        int counter = 0;
        for (int i = 0; i <= arrayRemoved.Length; i++)
        {
            if (i != indexToRemove)
            {
                arrayRemoved[counter] = arrayOriginal[i];
                counter++;
            }

        }

        return arrayRemoved;

    }

    public static Pokemon[] SortPokemonsByLevel(Pokemon[] arrayToSort)
    {
     
        bool isSorted = true;

        do
        {
            isSorted = true;
            for (int i = 0; i < arrayToSort.Length - 1; i++)
            {


                if (arrayToSort[i].Level > arrayToSort[i + 1].Level)
                {
                    Pokemon TemporaryPokemon = arrayToSort[i];
                    arrayToSort[i] = arrayToSort[i + 1];
                    arrayToSort[i + 1] = TemporaryPokemon;
                    isSorted = false;

                }

            }
        } while (!isSorted);
        
        return arrayToSort;

    }


    //Fonctions données pour lecture et écriture dans un fichier

    //Important: Le but est de vous donner quelques Pokemons au départ pour travailler l'affichage
    //           Les Pokemons que vous ajouterez ne seront pas sauvegardés entre les exécutions

    private static Pokemon[] ReadPokemonsFromFile(string fileName)
    {
        List<Pokemon> allPokemons = new List<Pokemon>();
        string[] allLines = ReadFile(fileName);
        for (int i = 0; i < allLines.Length && !String.IsNullOrEmpty(allLines[i]); i++)
        {
            string[] currentLine = allLines[i].Split(",", StringSplitOptions.RemoveEmptyEntries);
            Pokemon newPokemon = new Pokemon();
            newPokemon.Name = currentLine[0];
            newPokemon.Experience = int.Parse(currentLine[1]);
            newPokemon.Type = int.Parse(currentLine[2]);
            newPokemon.Level = int.Parse(currentLine[3]);
            newPokemon.Nature = int.Parse(currentLine[4]);
            allPokemons.Add(newPokemon);
        }
        return allPokemons.ToArray();
    }
    public static string[] ReadFile(string fileName)
    {
        StreamReader reader = new StreamReader(fileName, System.Text.Encoding.UTF8);
        List<string> allLines = new List<string>();

        while (!reader.EndOfStream)
        {
#pragma warning disable CS8600 // Conversion de littéral ayant une valeur null ou d'une éventuelle valeur null en type non-nullable.
            string line = reader.ReadLine();
#pragma warning restore CS8600 // Conversion de littéral ayant une valeur null ou d'une éventuelle valeur null en type non-nullable.
            allLines.Add(line);
        }

        reader.Close();

        return allLines.ToArray();
    }
}