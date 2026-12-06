using System.Collections.Generic;

int[] artifacts = {104, 208, 315, 421, 512, 630, 745, 890, 950};

int binSearch(int[] tab, int val) {
  int left = 0;
  int right = tab.Length - 1;

  while(left <= right) {
    int mid = left + (right - left) / 2;

    if(tab[mid] == val)
      return mid;
    
    if(val > tab[mid])
      left = mid + 1;
    else
      right = mid - 1;
  }

  return -1;
}

int userInput = 0;

Console.Write("Number: ");
while(!int.TryParse(Console.ReadLine()!, out userInput)) {}

int index = binSearch(artifacts, userInput);

Console.WriteLine($"Found: {index != -1}\nIndex: {index}");
