// 7-тапсырма: Құрылымдармен жұмыс (нұсқа 3)
// Манасұлы Алмасбек, ИСк-25-1б

AEROFLOT[] flights = new AEROFLOT[5];

Console.WriteLine("5 рейс туралы мәліметтерді енгізіңіз.");

for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine();
    Console.WriteLine("{0}-рейс:", i + 1);

    Console.Write("Баратын пункті: ");
    flights[i].Destination = Console.ReadLine() ?? "";

    Console.Write("Рейс нөмірі: ");
    int number;
    while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
    {
        Console.Write("Қате! Оң бүтін сан енгізіңіз: ");
    }
    flights[i].FlightNumber = number;

    Console.Write("Ұшақ типі: ");
    flights[i].PlaneType = Console.ReadLine() ?? "";
}

Console.WriteLine();
Console.WriteLine("Енгізілген рейстер:");
Console.WriteLine("{0,-20} | {1,-12} | {2,-15}", "Баратын пункті", "Рейс нөмірі", "Ұшақ типі");
Console.WriteLine(new string('-', 53));
for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine("{0,-20} | {1,-12} | {2,-15}", flights[i].Destination, flights[i].FlightNumber, flights[i].PlaneType);
}

// Рейс нөмірі бойынша өсу ретімен сұрыптау (көпіршікті сұрыптау)
for (int i = 0; i < flights.Length - 1; i++)
{
    for (int j = 0; j < flights.Length - 1 - i; j++)
    {
        if (flights[j].FlightNumber > flights[j + 1].FlightNumber)
        {
            AEROFLOT temp = flights[j];
            flights[j] = flights[j + 1];
            flights[j + 1] = temp;
        }
    }
}

Console.WriteLine();
Console.WriteLine("Рейс нөмірі бойынша сұрыпталған рейстер:");
Console.WriteLine("{0,-20} | {1,-12} | {2,-15}", "Баратын пункті", "Рейс нөмірі", "Ұшақ типі");
Console.WriteLine(new string('-', 53));
for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine("{0,-20} | {1,-12} | {2,-15}", flights[i].Destination, flights[i].FlightNumber, flights[i].PlaneType);
}

// Баратын пункті бойынша іздеу
Console.WriteLine();
Console.Write("Іздейтін баратын пунктті енгізіңіз: ");
string city = (Console.ReadLine() ?? "").Trim();

bool found = false;
for (int i = 0; i < flights.Length; i++)
{
    if (flights[i].Destination.Trim().ToLower() == city.ToLower())
    {
        if (!found)
        {
            Console.WriteLine("{0,-12} | {1,-15}", "Рейс нөмірі", "Ұшақ типі");
            Console.WriteLine(new string('-', 30));
        }
        Console.WriteLine("{0,-12} | {1,-15}", flights[i].FlightNumber, flights[i].PlaneType);
        found = true;
    }
}

if (!found)
{
    Console.WriteLine("табылмады");
}

struct AEROFLOT
{
    public string Destination;  // баратын пункті
    public int FlightNumber;    // рейс нөмірі
    public string PlaneType;    // ұшақ типі
}
