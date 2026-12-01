using System.Collections.Generic;
using System.Data.Common;
// Console.Write("Введите целое число: ");
// int number = int.Parse(Console.ReadLine() ?? "");
// Console.WriteLine($"Число: {number}");



// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine($"Число: {number}");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }

// Console.WriteLine("Программа продолжает работу");





// try
// {
//    Console.Write("Введите целое число: ");
//    int number = int.Parse(Console.ReadLine() ?? "");

//    Console.WriteLine($"Число: {number}");
// }
// catch (FormatException)
// {
//    Console.WriteLine("Ошибка: введите целое число");
// }




// void AddScore(List<int> scores, int score)
// {
//    if (score < 0 || score > 100)
//    {
//       throw new ArgumentOutOfRangeException(
//           nameof(score), "Результат должен быть от 0 до 100");
//    }

//    scores.Add(score);
// }



// List<int> testScores = new List<int>();

// try
// {
//     AddScore(testScores, 80);
//     AddScore(testScores, -5);
//     AddScore(testScores, 90);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }

// Console.WriteLine($"Сохранено результатов: {testScores.Count}");



void AddScore(List<int> scores, int score)
{


   if (score < 0 || score > 100)
   {
      throw new ArgumentOutOfRangeException(nameof(score), "от 0 до 100");
   }
   scores.Add(score);
}



// try
// {
//    Console.Write("Введите целое число: ");
//    int number = int.Parse(Console.ReadLine() ?? "");
//    Console.WriteLine($"Число: {number}");
// }
// catch (FormatException)
// {
//    Console.WriteLine("Ошибка: введите целое число");
// }
// catch (OverflowException)
// {
//    Console.WriteLine("Ошибка: число вне диапазона int");
// }
// finally
// {
//    Console.WriteLine("Попытка ввода завершена");
// }



// Console.Write("Введите целое число: ");
// string input = Console.ReadLine() ?? "";

// if (int.TryParse(input, out int number))
// {
//    Console.WriteLine($"Число: {number}");
// }
// else
// {
//    Console.WriteLine("Не удалось прочитать целое число");
// }



int ReadCount()
{
   while (true)
   {
      Console.Write("Сколько результатов сохранить (0–10): ");
      string input = Console.ReadLine() ?? "";

      if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
      {
         return count;
      }

      Console.WriteLine("Введите целое число от 0 до 10");
   }
}



string input = "abc";
if (int.TryParse(input, out int number))
{
   Console.WriteLine($"Принято число: {number}");
}
else
{
   Console.WriteLine("Не удалось прочитать целое число");
}



int count = ReadCount();
List<int> scores = new List<int>();
int errors = 0;

while (scores.Count < count)
{
   try
   {
      Console.Write($"Результат {scores.Count + 1}: ");
      int score = int.Parse(Console.ReadLine() ?? "");
      AddScore(scores, score);
      Console.WriteLine("Результат сохранён");
   }
   catch (FormatException)
   {
      errors++;
      Console.WriteLine("Ошибка: введите целое число");
   }
   catch (OverflowException)
   {
      errors++;
      Console.WriteLine("Ошибка: число вне диапазона int");
   }
   catch (ArgumentOutOfRangeException)
   {
      errors++;
      Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
   }
   finally
   {
      Console.WriteLine("Попытка ввода завершена");
   }
}


int SumScores(List<int> scores)
{
   int sum = 0;

   foreach (int score in scores)
   {
      sum += score;
   }

   return sum;
}

int sum = SumScores(scores);

Console.WriteLine();
Console.WriteLine(">>> Итоги ввода <<<");
Console.WriteLine();
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");
Console.WriteLine("Результаты:");

if (scores.Count == 0)
{
   Console.WriteLine("Список пуст");
}
else
{
   for (int i = 0; i < scores.Count; i++)
   {
      Console.WriteLine($"{i}: {scores[i]}");
   }
}

Console.WriteLine($"Сумма: {sum}");

if (scores.Count == 0)
{
   Console.WriteLine("Среднее не вычисляется: список пуст");
}
else
{
   double average = (double)sum / scores.Count;
   Console.WriteLine($"Среднее: {average}");
}
