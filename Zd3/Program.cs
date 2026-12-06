using System.Collections.Generic;

List<string> items = new List<string>();
items.Add("Miecz");
items.Add("Mikstura");
items.Add("Mapa");

foreach(string item in items) {
  Console.WriteLine($"- {item}");
}

Console.WriteLine($"Items count: {items.Count}");

Console.Write("Add item: ");
string itemCheck = "";

while(itemCheck == String.Empty) {
  itemCheck = "";
  itemCheck = Console.ReadLine()!;
  
  // If first character is eniter space or tab, rest shouldnt be considered. Error check for only white chars
  if(itemCheck != String.Empty && (itemCheck[0] == ' ' || itemCheck[0] == '\t')) {
    itemCheck = "";

    continue;
  }
}

items.Add(itemCheck);
itemCheck = "";

Console.Write("Remove item: ");

while(itemCheck == String.Empty) {
  itemCheck = "";
  itemCheck = Console.ReadLine()!;

  if(itemCheck != String.Empty && (itemCheck[0] == ' ' || itemCheck[0] == '\t')) {
    itemCheck = "";

    continue;
  }
}

items.Remove(itemCheck);

foreach(string item in items) {
  Console.WriteLine($"- {item}");
}
