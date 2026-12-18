namespace C50_GSat_Basics05
{

    // Question 4 (part 1): an enum is a set of named constant values.
    enum Genre
    {
        Fiction,    // 0
        NonFiction, // 1
        Science     // 2
    }

    class Book
    {
        // Question 1: private = accessible only inside this class.
        private string password = "secret";

        // Question 2: internal = accessible anywhere inside the same project (assembly).
        internal int copiesInStock = 5;

        // Question 3: public = accessible from anywhere.
        public string Title;

        // Question 4 (part 2): a property of type Genre.
        public Genre Genre { get; set; }

        // Code inside the class CAN use the private field.
        public int GetPasswordLength()
        {
            return password.Length;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            // ===================== Question 1 =====================
            // Add a private string password = "secret"; field to a Book class.
            // Try to print it from Main (outside the class). What happens, and why?
            Console.WriteLine("--- Question 1 ---");
            // Console.WriteLine(book.password); // Remove the // at the start of this line to see the error.
            // What happens: compile error CS0122 - 'Book.password' is inaccessible due to its protection level.
            // Why: a private member can only be used inside the class where it is declared.
            Console.WriteLine("Password length (read through a public method): " + book.GetPasswordLength());

            // ===================== Question 2 =====================
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main.
            // Does it compile? Why?
            Console.WriteLine("--- Question 2 ---");
            Console.WriteLine("Copies in stock: " + book.copiesInStock);
            // Yes, it compiles. Expected output: 5
            // Why: internal members are accessible anywhere in the same project (assembly),
            // and Main is in the same project as Book.

            // ===================== Question 3 =====================
            // Add a public string Title; field to Book. Set it and print it from Main.
            Console.WriteLine("--- Question 3 ---");
            book.Title = "Clean Code";
            Console.WriteLine("Title: " + book.Title);

            // ===================== Question 4 =====================
            // Declare an enum Genre { Fiction, NonFiction, Science }.
            // Add a Genre property to Book, assign it Genre.Science, and print it.
            Console.WriteLine("--- Question 4 ---");
            book.Genre = Genre.Science;
            Console.WriteLine("Genre: " + book.Genre); // Prints the name: Science

            // ===================== Question 5 =====================
            // Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine("--- Question 5 ---");
            Console.WriteLine("Fiction = " + (int)Genre.Fiction);       // 0
            Console.WriteLine("NonFiction = " + (int)Genre.NonFiction); // 1
            Console.WriteLine("Science = " + (int)Genre.Science);       // 2
            // Why: by default, enum values are numbered starting from 0 in the order they are declared.

            // ===================== Question 6 =====================
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.
            Console.WriteLine("--- Question 6 ---");
            int genreNumber = 1;
            Genre genreFromNumber = (Genre)genreNumber;
            Console.WriteLine("Genre from number " + genreNumber + ": " + genreFromNumber); // NonFiction

            // ===================== Question 7 =====================
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Console.WriteLine("--- Question 7 ---");
            Genre genre = Genre.Fiction;
            string genreAsString = genre.ToString();
            Console.WriteLine("Genre as string: " + genreAsString); // Fiction

            // ===================== Question 8 =====================
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse()
            // and print the result.
            Console.WriteLine("--- Question 8 ---");
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText); // Newer .NET also has Enum.Parse<Genre>(...).
            Console.WriteLine("Parsed genre: " + parsedGenre); // Science
            // Note: Enum.Parse throws an exception if the text is not a valid Genre name.

            // ===================== Question 9 =====================
            // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse()
            // to attempt the conversion. Print "Unknown genre" if it fails.
            Console.WriteLine("--- Question 9 ---");
            genreText = "Mystery"; // Reuse the same variable from Question 8 with a new value.
            if (Enum.TryParse(genreText, out Genre tryParsedGenre))
            {
                Console.WriteLine("Parsed genre: " + tryParsedGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre"); // This line runs because "Mystery" is not in the enum.
            }

        }
    }
}
