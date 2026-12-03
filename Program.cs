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
    else if (temp >= 0 && temp >= 15)
    {
        recomendation = "Прохладно, нужна куртка";
    }
    else if (temp > 16 && temp <= 25)
    {
        recomendation = "Тепло, хватит кофты";
    }
    else
    {
        recomendation = "Жарко, берите футболку";
    }
    Console.WriteLine($"Температура: {temp} - {recomendation}");
}
    