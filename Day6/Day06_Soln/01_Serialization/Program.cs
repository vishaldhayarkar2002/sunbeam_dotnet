using System.Collections;
using System.Dynamic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _01_Serialization
{
    public class Book
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; }
        [JsonPropertyName("author")]
        public string Author { get; set; }
        [JsonPropertyName("subject")]
        public string Subject { get; set; }
        [JsonPropertyName("price")]
        public double Price { get; set; }
        [JsonIgnore]
        public double Tax
        {
            get { return Price * 0.15; }
        }
        public override string ToString()
        {
            return $"Book => Id: {Id}, Title: {Title}, Author: {Author}, Subject: {Subject}, Price: {Price}";
        }
    }
    internal class Program
    {
            public static List<Book> list = new List<Book>()
            {
                new Book() { Id=1, Title="Atlas Shrugged", Author="Ayn Rand", Subject="Fiction", Price=657.55},
                new Book() { Id=2, Title="1984", Author="George Orwell", Subject="Dystopian Fiction", Price=399.99 },
                new Book() { Id=3, Title="To Kill a Mockingbird", Author="Harper Lee", Subject="Fiction", Price=349.50 },
                new Book() { Id=4, Title="The Great Gatsby", Author="F. Scott Fitzgerald", Subject="Classic Fiction", Price=299.00 },
                new Book() { Id=5, Title="Brave New World", Author="Aldous Huxley", Subject="Science Fiction", Price=375.75 },
                new Book() { Id=6, Title="The Catcher in the Rye", Author="J.D. Salinger", Subject="Fiction", Price=325.40 },
                new Book() { Id=7, Title="The Hobbit", Author="J.R.R. Tolkien", Subject="Fantasy", Price=450.00 },
                new Book() { Id=8, Title="Fahrenheit 451", Author="Ray Bradbury", Subject="Dystopian Fiction", Price=289.99 },
                new Book() { Id=9, Title="Pride and Prejudice", Author="Jane Austen", Subject="Classic Romance", Price=310.25 },
                new Book() { Id=10, Title="The Alchemist", Author="Paulo Coelho", Subject="Philosophical Fiction", Price=360.00 },
            };
        static void Main1(string[] args)
        {
            // XML Serialization & Deserialization
            // create serializer
            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));
            // open file
            FileStream fs = new FileStream(@"D:\books.xml", FileMode.Create, FileAccess.ReadWrite);
            // serialize the object
            serializer.Serialize(fs, list);
            Console.WriteLine("File Saved.");
            // take file pos to the start of file
            fs.Seek(0, SeekOrigin.Begin);
            // deserialize the object
            List<Book> newlist = (List<Book>)serializer.Deserialize(fs);
            // close file
            fs.Close();
            foreach(var book in newlist)
                Console.WriteLine(book);
        }
        static void Main2(string[] args)
        {
            // JSON Serialization & Deserialization
            // open file
            using (FileStream fs = new FileStream(@"D:\books.json", FileMode.Create, FileAccess.ReadWrite))
            {
                // serialize the object
                JsonSerializer.Serialize(fs, list);
                Console.WriteLine("File Saved.");
                // take file pos to the start of file
                fs.Seek(0, SeekOrigin.Begin);
                // deserialize the object
                List<Book> newlist = (List<Book>)JsonSerializer.Deserialize(fs, typeof(List<Book>));

                foreach (var book in newlist)
                    Console.WriteLine(book);
            }// close file ==> fs.Dispose();
        }
        class Novel
        {
            [JsonPropertyName("srno")]
            public int Id { get; set; }
            [JsonPropertyName("title")]
            public string Name { get; set; }
            [JsonPropertyName("category")]
            public string Category { get; set; }
            [JsonPropertyName("author")]
            public string Author { get; set; }
            [JsonPropertyName("price")]
            public double Price { get; set; }
            public override string ToString()
            {
                return $"Novel => Id: {Id}, Name: {Name}, Author: {Author}, Category: {Category}, Price: {Price}";
            }
        }
        static void Main(string[] args)
        {
            string url = @"https://nilesh-g.github.io/learn-web/data/novels.json";
            using (HttpClient client = new HttpClient())
            {
                string text = client.GetStringAsync(url).Result;
                //Console.WriteLine(text);
                List<Novel> novels = (List<Novel>)JsonSerializer.Deserialize(text, typeof(List<Novel>));
                foreach (var item in novels)
                    Console.WriteLine(item);
            } // client.Dispose(); // destroy the client
        }
    }
}
