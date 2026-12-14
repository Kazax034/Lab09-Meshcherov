
int totalExercises = 8;

for (int number = totalExercises; number >= 1; number--)
{
    Console.WriteLine($"Упражнение {number}");
}

Console.WriteLine("Домашнее задание готово");


for (int room = 5; room <= 50; room += 5)
{
    Console.WriteLine($"Кабинет {room}");
}


int totalWeeks = 3;

for (int week = 1; week <= totalWeeks; week++)
{
    for (int day = 1; day <= 5; day++)
    {
        Console.WriteLine($"Неделя {week}, день {day}");
    }

    Console.WriteLine("^_^");
}


int skipped = 0;

for (int ticket = 1; ticket <= 30; ticket++)
{
    if (ticket == 4 || ticket == 12 || ticket == 19)
    {
        skipped++;
        continue;
    }

    Console.WriteLine($"Первый доступный билет: {ticket}");
    Console.WriteLine($"Пропущено билетов: {skipped}");
    break;
}


for (;;)
{
    Console.Write("Введите код группы (для выхода — выход): ");

    string groupCode = Console.ReadLine();

    if (groupCode == "выход")
    {
        break;
    }

    Console.WriteLine($"Записан код группы: {groupCode}");
}

Console.WriteLine("Работа с журналом завершена");


int N = 20;

for (int i = 1; i <= N; i++)
{
    if (i % 2 != 0)
    {
        Console.WriteLine(i);
    }
}


for (int i = 100; i >= 0; i -= 10)
{
    Console.WriteLine(i);
}


for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine($"Найденное число: {i}");
        break;
    }
}


for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        if (i + j == 6)
        {
            Console.WriteLine($"Пара: ({i}, {j})");
            break;
        }
    }
}

