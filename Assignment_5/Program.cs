using System.Drawing;
using Microsoft.VisualBasic;

Console.WriteLine("El Gazar");


#region Question 1
//Add a private string password = "secret"; field to a Book class. Try to print it from Main
//(outside the class). What happens, and why?
//Book book = new Book();
//Console.WriteLine(book.password);

//'Book.password' is inaccessible due to its protection level print error do`nt run..
#endregion


#region Question 2
//Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
//Why ?

//Book book = new Book();
//Console.WriteLine(book.copiesInStock);
//// means the member is accessible from any code inside the same assembly

#endregion

#region Question 3
//Add a public string Title; field to Book. Set it and print it from Main.

//Book book = new Book();
//book.Title = "gazar..";
//Console.WriteLine(book.Title);

#endregion

#region Question 4
//Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
//assign it Genre.Science, and print it.



//Book book = new Book();
//book.genre = Genre.Science;
//Console.WriteLine(book.genre);
//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

#endregion

#region Question 5
//Q5. Using the Genre enum above, print the underlying int value of
//Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

//for (int i = 0; i < 3; i++)
//{
//    Console.WriteLine((int)(Genre)i);
//}

#endregion


#region Question 6
//Q6. Given int genreNumber = 1;, cast it into a Genre value and print the result.

//int genreNumber = 1;

//Console.WriteLine((Genre)genreNumber);

#endregion

#region Question 7
//Q7. Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

//Genre genre = Genre.Fiction;
//string genreString = genre.ToString();
//Console.WriteLine(genreString);

#endregion


#region Question 8
//Q8. Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
//print the result.

//string genreText = "Science";
//Console.WriteLine(Enum.Parse(typeof(Genre),genreText));

#endregion

#region Question 9
//Q9. Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
//attempt the conversion.Print "Unknown genre" if it fails.

string genreText = "Mystery";
string result= Enum.TryParse(genreText, out Genre genre) ? genre.ToString() : "Unknown genre";
Console.WriteLine(result);
#endregion
class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;

    public string Title;

    public Genre genre;

}

enum Genre
{
    Fiction,
    NonFiction,
    Science
}