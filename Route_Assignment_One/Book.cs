using System;
using System.Collections.Generic;
using System.Text;

namespace Route_Assignment_One
{
	internal class Book
	{
		public string Title { get; set; }
		public int Pages { get; set; }
		public Book(string title, int pages)
		{
			Title = title;
			Pages = pages;
		}
	}
}
