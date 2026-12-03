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

Book book = new Book();
book.Title = "gazar..";
Console.WriteLine(book.Title);

#endregion

class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;

    public string Title;
}