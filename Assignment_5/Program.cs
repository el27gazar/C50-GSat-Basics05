Console.WriteLine("El Gazar");


#region Question 1
//Add a private string password = "secret"; field to a Book class. Try to print it from Main
//(outside the class). What happens, and why?
Book book = new Book();
Console.WriteLine(book.password);
//'Book.password' is inaccessible due to its protection level
#endregion
class Book
{
    private string password = "secret";
    
}