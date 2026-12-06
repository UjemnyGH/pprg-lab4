using System.Collections.Generic;

int[] artifacts = {104, 208, 315, 104, 421, 512, 208, 630};

///
/// Returns count of items in tab; 0 when not found
///
int searchAndCount(int[] tab, int searched, out int firstIndex) {
  int count = 0;
  firstIndex = -1;
  
  for(int i = 0; i < tab.Length; i++) {
    if(tab[i] == searched) {
      count++;
      
      if(firstIndex == -1)
        firstIndex = i;
    }
  }

  return count;
}

int userInput = 0;

Console.WriteLine("Artefact (int): ");
while(!int.TryParse(Console.ReadLine()!, out userInput)) {}

int first = 0;
int count = searchAndCount(artifacts, userInput, out first);

Console.WriteLine($"Found: {first != -1}\nFirst index: {first}\nCount: {count}");
