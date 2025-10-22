using lesson2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace lesson2
{
   
    public class Program1
    {
        
        const string FILENAME = @"C:\Users\e0556\Desktop\אלישבע 0556752663\Documents\אלישבע\מסלול הנדסאים\שנה ב\C#\Lesson6\file1.txt";
        public static void Write(List<Shelf<Book>> shelves)
        {

            StreamWriter streamWriter;
            streamWriter = new StreamWriter(FILENAME, false);
            foreach (Shelf<Book> shelf in shelves)
            {
                foreach (Book book in shelf.Items)
                {
                    streamWriter.WriteLine(book);
        


                }
            }
            streamWriter.Close();

        }
        public static void Read()
        {
            if (!File.Exists(FILENAME))
                throw new FileNotFoundException("not found", FILENAME);
            StreamReader streamReader;
            streamReader = new StreamReader(FILENAME);
            List<Book> info = new List<Book>();
            while (!streamReader.EndOfStream)
            {
                string? str = streamReader.ReadLine();
                var arr = str.Split(' ');
                info.Add(new Book { BookName = arr[1], Type = arr[2] });

            }
            streamReader.Close();
        }

    }
}

    



    
        

       