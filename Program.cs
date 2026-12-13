  // Q1 


double[]prices = { 25.5, 40.0, 33.75 };

Console.WriteLine(prices[1]);


  // Q2 


int[,] shelfCopies =
{
    { 3, 5 },
    { 1, 4 }
};

Console.WriteLine(shelfCopies[1, 0]);


  // Q3 

static void PrintWelcomeMessage()
{
    Console.WriteLine("Welcome to the Library");
}
PrintWelcomeMessage();


  // Q4 

PrintBookTitle("Clean Code");

static void PrintBookTitle(string title)
{
    Console.WriteLine("Book title " + title);
}


   // Q5 

int pages = 400;

AddBonusPages(pages);

Console.WriteLine(pages);
static void AddBonusPages(int pages)
{
    pages = pages + 50;
}

   // Q6 


double[] discountPrices = { 25.5, 40.0 };

ApplyDiscount(discountPrices);

Console.WriteLine(discountPrices[0]);

static void ApplyDiscount(double[] prices)
{
    prices[0] = prices[0] - 5;
}

  // Q7 

int pagesByRef = 400;

AddBonusPagesByRef(ref pagesByRef);

Console.WriteLine(pagesByRef);

static void AddBonusPagesByRef(ref int pages)
{
    pages = pages + 50;
}

  // Q8

ReplaceArray(ref discountPrices);

Console.WriteLine(discountPrices.Length);

static void ReplaceArray(ref double[] prices)
{
    prices = new double[] { 10.0, 12.5, 15.0 };
}

   // Q9

PrintBookInfo("Clean Code");

PrintBookInfo("C# Basics", 450);

static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine("Book: " + title);
    Console.WriteLine("Pages: " + pages);
}

   // Q10 

PrintBookInfo(pages: 500, title: "C# Programming");


