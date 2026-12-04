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

    public void setReleaseYear(int year) {
        if (year < 1900)
            return;
        ReleaseYear = year;
    }
}