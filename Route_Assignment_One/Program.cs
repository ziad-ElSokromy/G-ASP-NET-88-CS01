namespace Route_Assignment_One
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Book book1 = new Book("The Great Gatsby", 180);

			object obj = book1;
			Console.WriteLine(obj);

			Console.WriteLine(book1.ToString());
			Console.WriteLine(book1.Equals(book1));
			Console.WriteLine(book1.GetHashCode());
			Console.WriteLine(book1.GetType());

			//int pages = "464"; Compile-time error — you can't put text (string) into an int variable.

			int pages = Convert.ToInt32("464");
			Console.WriteLine($"Pages: {pages}");

			try
			{
				int x = 10;
				int y = 0;
				int result = x / y;
			}
			catch (DivideByZeroException ex)
			{
				Console.WriteLine("Cannot divide by zero.");
			}
			finally
			{
				Console.WriteLine("Done");
			}

			int Pages = 300;
			double Z = Pages;
			Console.WriteLine(Z);

			double Number = 49.99;
			int IntNumber = (int)Number;
			Console.WriteLine($"After casting: {IntNumber}");

			string pagesText = "464";
			int pagesInt = Convert.ToInt32(pagesText);
			Console.WriteLine($"After convert: {pagesInt}");

			string yearText = "2023";
			int yearInt = int.Parse(yearText);
			Console.WriteLine($"After Parseing: {yearInt}");

			string badText = "abc";
			if (!int.TryParse(badText, out int Result))
			{
				Console.WriteLine("Invalid number.");
			}

			int pages2 = 464;
			string pagesString = pages2.ToString();
			Console.WriteLine($"After ToString: {pagesString}");
			Console.WriteLine($"Type after ToString: {pagesString.GetType()}");

			int copies = 100;
			object obj2 = copies;
			Console.WriteLine($"After boxing: {obj2}");
			int newCopies = (int)obj2;
			Console.WriteLine($"After unboxing: {newCopies}");

			int? year = null;
			Console.WriteLine(year.HasValue);
			year = 2023;
			Console.WriteLine(year.Value);

			string? reviewer = null; 
			Console.WriteLine(reviewer == null);

			Book? book = null;
			string? title = book?.Title; 
			Console.WriteLine(title);

			string? title1 = null;
			Console.WriteLine(title ?? "Untitled");
			title1 ??= "Untitled";
			Console.WriteLine(title);

			string name = "Ziad";
			string confirmedName = name!;// name! error vs22 , Feature 'nullable reference types' is not available
			Console.WriteLine(confirmedName);	
		}
	}
}
