using System.Collections.Generic;

Dictionary<string, int> itemPrice = new Dictionary<string, int>();
itemPrice.Add("Miecz", 100);
itemPrice.Add("Tarcza", 75);
itemPrice.Add("Mikstura", 20);

foreach(KeyValuePair<string, int> item in itemPrice) {
  Console.WriteLine($"{item.Key}: {item.Value}");
}

Console.Write("Nazwa nowego przedmiotu: ");

string itemName = Console.ReadLine()!;
int price = 0;
bool priceIsCorrect = false;

while(!priceIsCorrect) {
  Console.Write("Cena: ");
  priceIsCorrect = int.TryParse(Console.ReadLine()!, out price);

  if(!priceIsCorrect || price < 0) {
    priceIsCorrect = false;
    price = 0;

    continue;
  }
}

if(!itemPrice.ContainsKey(itemName))
  itemPrice.Add(itemName, price);

Console.Write("Sprawdz przedmiot: ");
itemName = Console.ReadLine()!;

Console.WriteLine($"Exist: {itemPrice.ContainsKey(itemName)}");

if(itemPrice.ContainsKey(itemName))
  Console.WriteLine($"Cena {itemName}: {itemPrice[itemName]}");

foreach(KeyValuePair<string, int> item in itemPrice) {
  Console.WriteLine($"{item.Key}: {item.Value}");
}
