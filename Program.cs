//задание 1
int[] temps = { -5, 0, 12, 26, 18, -1, 31 };
//проходим по каждому эллементу в массиве циклом
foreach (int temp in temps)
{
    string recomendation;
    if (temp < 0)
    {
        recomendation = "Холодно, наденьте пуховик";
    }
    else if (temp >= 0 && temp <= 15)
    {
        recomendation = "Прохладно, нужна куртка";
    }
    else if (temp >= 16 && temp <= 25)
    {
        recomendation = "Тепло, хватит кофты";
    }
    else
    {
        recomendation = "Жарко, берите футболку";
    }
    Console.WriteLine($"Температура: {temp} - {recomendation}");
}

//задание 3
for (int num = 1; num <= 30; num++) // создаем цикл for
{
    if (num % 3 == 0 && num % 5 == 0) { Console.WriteLine("FizzBuzz"); }
    else if (num % 3 == 0) { Console.WriteLine("Fizz"); }
    else if (num % 5 == 0) { Console.WriteLine("Buzz"); }
    else { Console.WriteLine(num); }
}

//задание 4
string secret = "csharp123";
int x = 0; //счетчик попыток
string password = "";
do
{
    Console.Write("Введите пароль: ");
    password = Console.ReadLine();
    if (password == secret)
    {
        Console.WriteLine("Доступ разрешён");
        break; //прерываем цикл
    }
    x++;
} while (x < 3); //макс кол-во неудачных попыток
if (password != secret) { Console.WriteLine("Аккаунт заблокирован"); }

//задание 5
int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };
int max = numbers[0];
int s = 0; //сумма четных
int c = 0; //количество чисел
foreach (int n in numbers)
{
    if (n > max) max = n;
    if (n % 2 == 0) s += n;
    if (n > 10 && n < 25) c++;
}
Console.WriteLine($"Максимум: {max}");
Console.WriteLine($"Сумма чётных: {s}");
Console.WriteLine($"Чисел от 10 до 25: {c}");
