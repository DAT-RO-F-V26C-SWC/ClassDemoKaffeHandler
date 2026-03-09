// See https://aka.ms/new-console-template for more information
using ClassDemoKaffeHandler;

Console.WriteLine("Hello, World!");

Coffee kaffe1 = new Coffee(1, "arabica", "Brasilien", "mellem", false, 400, 51);
Coffee kaffe2 = new Coffee(3, "arabica", "Columbia", "mellem", false, 500, 65);
Coffee kaffe3 = new Coffee(4, "arabica", "Peru", "mørk", true, 250, 60);

Console.WriteLine(kaffe1);
Console.WriteLine(kaffe2);
Console.WriteLine(kaffe3);


CoffeeStore store = new CoffeeStore();
store.Add(kaffe1);
store.Add(kaffe2);
store.Add(kaffe3);
store.Add(new Coffee(5, "robusta", "Kenya", "mellem", false, 400, 49));
store.Add(new Coffee(6, "robusta", "Kenya", "lys", true, 250, 49));
store.Add(new Coffee(7, "arabica", "Kenya", "mellem", false, 350, 45));

Console.WriteLine(store); // benytte ToString


// variable til resultater
Coffee kaffe = null;
List<Coffee> kaffeListe = null;

/*
 * Finder med nummer
 */
Console.WriteLine(" finder nummer 3 og nummer 30");
kaffe = store.GetCoffeeByNumber(3);
Console.WriteLine(kaffe);

kaffe = store.GetCoffeeByNumber(30); // findes ikke
Console.WriteLine(kaffe);


/*
 * best offer + best offer relative
 */
Console.WriteLine(" finder billigste og billigste pr kg");
kaffe = store.GetBestOffer();
Console.WriteLine(kaffe);

kaffe = store.GetBestOfferRelative();
Console.WriteLine(kaffe);

/*
 * henter alle økologiske
 */
Console.WriteLine(" alle økologiske");
kaffeListe = store.AllOrganic();
PrintCoffeeList(kaffeListe);

/*
 * Henter ristningsgrad
 */
Console.WriteLine(" Alle ristningsgrader lys, mellem, mørk, udef");
// lys
kaffeListe = store.AllRoatsted("lys");
PrintCoffeeList(kaffeListe);

// mellem
kaffeListe = store.AllRoatsted("mellem");
PrintCoffeeList(kaffeListe);

// mørk
kaffeListe = store.AllRoatsted("mørk");
PrintCoffeeList(kaffeListe);

// findes ikke
kaffeListe = store.AllRoatsted("findes ikke");
PrintCoffeeList(kaffeListe);






// lille hjælpe metode til at udskrive en kaffe liste
void PrintCoffeeList(List<Coffee> coffeeList)
{
    Console.WriteLine(" NY Kaffe Liste ");
    foreach(Coffee coffee in coffeeList)
    {
        Console.WriteLine(coffee);
    }
    Console.WriteLine();
}