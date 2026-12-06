int[,] map = {
  {5, 0, 12, 3},
  {8, 15, 2, 0},
  {4, 7, 20, 6}
};

int[] hiAmount = {0, 0};
int allGold = 0;

for(int y = 0; y < map.GetLength(0); y++) {
  for(int x = 0; x < map.Length / map.GetLength(0); x++) {
    Console.Write($"{map[y, x]}, ");

    allGold += map[y, x];

    if(map[y, x] > map[hiAmount[1], hiAmount[0]]) {
      hiAmount[0] = x;
      hiAmount[1] = y;
    }
  }

  Console.WriteLine();
}

Console.WriteLine($"X: {map.Length / map.GetLength(0)}, Y: {map.GetLength(0)}");
Console.WriteLine($"Entire gold: {allGold}");
Console.WriteLine($"Highest amount of gold: X: {hiAmount[1]}, Y: {hiAmount[0]}");
