using System.Diagnostics;
using System.Runtime.CompilerServices;
using Exercices.Dtos;
using Exercices.Entities;
using Exercices.Interfaces;

namespace Exercices;

class Program
{
    static void Main(string[] args)
    {
        //Ex 01
        //Ex01 ex01 = new Ex01();
        //ex01.DescribeType(typeof(Movie));

        //Ex02
        //Ex02 ex02 = new Ex02();
        //Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8 };
        //Console.WriteLine(ex02.Dump(movie));

        //Ex03
        //Ex03 ex03 = new Ex03();
        //Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8, NullableTest = 43 };
        //ex03.DefineValue(movie, "NullableTest", null!);

        //Ex04
        //Ex04 ex04 = new Ex04();
        //Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8 };
        //ex04.SetPrivateField(movie, "_commentaireInterne", 43);

        //Ex05
        /*Ex05 ex05 = new Ex05();
        Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8 };
        string? userInput = null;

        while (userInput is null)
        {
            Console.WriteLine("Enter command name and separate parameters with a space :");

            //Wait user input
            userInput = Console.ReadLine();

            //Process user input and restart if empty
            if (userInput is null || string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("You entered a unknown command !");
                Console.WriteLine("Try again.");
                userInput = null;
                continue;
            }

            //Parse user input to command and parameters
            string[] inputParts = userInput.Split(' ');
            string methodName = inputParts[0];
            object[] parameters = [];
            if (inputParts.Length > 1)
                parameters = inputParts.Skip(1).ToArray();

            //Invoke command
            bool result = ex05.InvokeMethod(movie, methodName, parameters);
            if (!result)
            {
                Console.WriteLine("This command does not exists or does not match the expected signature!");
                Console.WriteLine("Try again.");
                userInput = null;
                continue;
            }

            //Command was well executed -> Go back to the begening
            userInput = null;
            continue;
        }*/

        //Ex06
        /*Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8 };
        Ex06 ex06 = new Ex06();
        List<string> validationErrors = ex06.Validate(movie);
        if (validationErrors.Count() is 0)
            Console.WriteLine("The object is valid !");
        else
        {
            foreach (string error in validationErrors)
                Console.WriteLine("Validation Error : {0}", error);
        }*/

        //Ex07
        //Ex07 ex07 = new Ex07();
        //ex07.List();

        //Ex08
        Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8, NullableTest = 20 };
        Console.WriteLine("Movie : " + movie.Resume());
        MovieDto dto = Ex08.Mapper<Movie, MovieDto>(movie);
        Console.WriteLine("MovieDto : " + dto.Resume());

        /*var chrono = Stopwatch.StartNew();
        Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8 };
        for (int i = 0; i < 1_000_000; i++)
        {
            MovieDto dto = Ex08.Mapper<Movie, MovieDto>(movie);
            //Console.WriteLine(dto.Resume());
        }
        chrono.Stop();
        Console.WriteLine($"Durée : {chrono.ElapsedMilliseconds} ms");*/
    }
}
