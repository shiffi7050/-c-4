using System;

namespace lesson2

{
    internal class Program
    {
        static void Main(string[] args)
        {

            try {

                List<Shelf<Book>> bookShelves = new List<Shelf<Book>> {
            new Shelf<Book>
            {  NumberShelf = 1,
               NumberRow = 1,
               Weight = 4 ,
               Items=new List<Book> {
            new Book { Name="Book" , Id=1111 , Price=100 , BookName="Magic"  , Type="Old" ,IsHardcover = false Company="X Company", Supplier="Y Supplier"},
            new Book { Name="Book" , Id=2222 , Price=120 , BookName="Hello"  , Type="Kids" ,IsHardcover = true,Company="Z Company", Supplier="Y Supplier" },
            }},

            new Shelf<Book>
            {
                NumberShelf = 2,
                NumberRow = 1,
                Weight = 3,
                Items = new List<Book> {
             new Book { Name="Book" , Id=3333 , Price=150 , BookName="House"  , Type="Kids" },
            new Book { Name="Book" , Id=4444 , Price=200 , BookName="Park"  , Type="Teenagers" },
            new Book { Name="Book" , Id=6666 , Price=110 , BookName="Fun"  , Type="Old" },
            }},

            new Shelf<Book>
            {
                NumberShelf = 3,
                NumberRow = 2,
                Weight = 2,
                Items = new List<Book> {
             new Book { Name="Book" , Id=5555 , Price=90 , BookName="Amazing"  , Type="Kids" },
            }}
            };

                var fullShelves =
                    from b in bookShelves
                    where b.Items.Count == b.Weight
                    select b;


                var kidsBooks =
                    from shelf in bookShelves
                    where shelf.Items.Any(book => book.Type == "Kids")
                    select shelf;



                var expensiveBooks =
                    from shelf in bookShelves
                    where shelf.Items.Any(book => book.Price > 130)
                    select shelf;



                var multipleBooks =
                   from s in bookShelves
                   where s.Items.Count > 1
                   select s;


                var letterBooks =
                   from s in bookShelves
                   where s.Items.Any(b => b.BookName.StartsWith("H"))
                   select s;


                Console.WriteLine("full shelves:");
                foreach (var shelf in fullShelves)
                    Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


                Console.WriteLine("\nkids books:");
                foreach (var shelf in kidsBooks)
                    Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");



                Console.WriteLine("\nexpensive books:");
                foreach (var shelf in expensiveBooks)
                    Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


                Console.WriteLine("\nmultiple books:");
                foreach (var shelf in multipleBooks)
                    Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");


                Console.WriteLine("\nbegins with letter 'H':");
                foreach (var shelf in letterBooks)
                    Console.WriteLine($"Shelf #{shelf.NumberShelf}, Row {shelf.NumberRow}");

                Program1.Write(bookShelves);
                Console.WriteLine("\n the file was created!!");
                Program1.Read();
                Console.WriteLine("\n the file was created!!");


                //שעור  4
                // שאילתות נוספות
                var hardcover =
                     from shelf in bookShelves
                     from book in shelf.Items
                     where book.IsHardcover && book.Price > 60
                     select book;

                Console.WriteLine("\nHardcover and Expensive Books (Price > 60):");
                foreach (var book in hardcover)
                    Console.WriteLine($"Book: {book.BookName}, Price: {book.Price}, Hardcover: {book.IsHardcover}");


                string targetCompany = "X Company";
                string targetSupplier = "Y Supplier";


                var itemsFromXandY =
                    from shelf in bookShelves
                    from item in shelf.Items
                    where item.Company == targetCompany && item.Supplier == targetSupplier
                    select item;


                Console.WriteLine($"\nItems from Company '{targetCompany}' and Supplier '{targetSupplier}':");
                foreach (var item in itemsFromXandY)
                    Console.WriteLine($"Book: {item.BookName}, Company: {item.Company}, Supplier: {item.Supplier}");


                var expensiveNotByY =
                    from shelf in bookShelves
                    from book in shelf.Items
                    where book.Price > 115 && book.Supplier != targetSupplier
                    select book;

                Console.WriteLine($"\nExpensive Books (Price > 115) NOT supplied by '{targetSupplier}':");
                foreach (var book in expensiveNotByY)
                    Console.WriteLine($"Book: {book.BookName}, Price: {book.Price}, Supplier: {book.Supplier}");




                var oldBooksFromTargetCompany =
                    from shelf in bookShelves
                    from book in shelf.Items
                    where book.Type == "Old" && book.Company == targetCompany
                    select book;

                Console.WriteLine($"\n'Old' Books from Company '{targetCompany}':");
                foreach (var book in oldBooksFromTargetCompany)
                    Console.WriteLine($"Book: {book.BookName}, Type: {book.Type}, Company: {book.Company}");

                Shelf<Book> firstShelf = bookShelves.First();





                var sortedByPrice = firstShelf.CustomSort(book => book.Price);

                Console.WriteLine($"\nBooks on Shelf #{firstShelf.NumberShelf} sorted by Price:");
                foreach (var book in sortedByPrice)
                {
                    Console.WriteLine($"- {book.BookName}, Price: {book.Price}");
                }

                
                var searchedBooks = firstShelf.CustomSearch(book => book.BookName.Length < 6);

                Console.WriteLine($"\nBooks on Shelf #{firstShelf.NumberShelf} with short names:");
                foreach (var book in searchedBooks)
                {
                    Console.WriteLine($"- {book.BookName}, Length: {book.BookName.Length}");
                }
            }
            }

               catch (ArgumentException ex)
               {
   
               Console.WriteLine( $"{ ex.Message} in parameter{ ex.ParamName}" );
               }
               catch (Exception ex) 
           {
               Console.WriteLine("שגיאה לא מוכרת");
               Console.WriteLine($"סוג שגיאה: {ex.GetType().Name}");
               Console.WriteLine($"פרטי הודעה: {ex.Message}");

            }
    }

    }
