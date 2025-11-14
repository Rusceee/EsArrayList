using System.Collections;


struct Books
{
    public string title;
    public string author;
    public int pages;
    public DateTime published;
}
class Program
{
    static void Main(string[] args)
    {
        Books book1;
        book1.title = "Lucida pelata";
        book1.author = "David Veneti";
        book1.pages = 69;
        book1.published = DateTime.Now;
        Console.WriteLine($"Titolo: {book1.title}, Autore: {book1.author}, Pagine: {book1.pages}, Pubblicato il: {book1.published}");
        ArrayList list = new ArrayList();
        list.Add(1);
        list.Add("two");
        list.Add(3.0);
        list.Add(true);
        list.Add(false);
        list.Add(DateTime.Now);

        try
        {
            for (int i = 0; i < 1e9; i++) // This will throw an exception when i >= list.Count
            {
                Console.WriteLine(list[i]);
            }

        }
        catch
        {
            Console.WriteLine("Errore nel ciclo for nella scrittura degli elementi");
        }
    }
}