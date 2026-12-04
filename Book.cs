public class Book {
    public string Name;
    public string Author;
    public string Genre;
    public int ReleaseYear;

    public Book(string name, string author, string genre, int year = 0) {
        Name = name;
        Author = author;
        Genre = genre;
        ReleaseYear = year;
    }
}