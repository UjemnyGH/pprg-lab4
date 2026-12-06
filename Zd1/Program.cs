int[] goldInRounds = {5, 12, 0, 8, 15};

Console.WriteLine($"Rounds: {goldInRounds.Length}");

int totalGold = 0;
int moreThan10Gold = 0;

Console.WriteLine("Gold in each round: ");

foreach(int gold in goldInRounds) {
  Console.WriteLine($"-\t{gold}");
  totalGold += gold;

  if(gold >= 10)
    moreThan10Gold++;
}

Console.WriteLine($"Avg gold: {(double)totalGold / (double)goldInRounds.Length}");

Console.Write("goldInRounds reversed = {");

for(int i = goldInRounds.Length - 1; i >= 0; i--) {
  Console.Write($"{goldInRounds[i]}, ");
}

Console.WriteLine("}");
