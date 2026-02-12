Console.WriteLine("Bem-bindo, digite uma temperatura em Celsius para converter para Fahrenheit ou Kelvin.");
string input = Console.ReadLine();
if (double.TryParse(input, out double celsius))
{
    double fahrenheit = (celsius * 9 / 5) + 32;
    double kelvin = celsius + 273.15;

    Console.WriteLine($"{celsius}°C é igual a {fahrenheit}°F e {kelvin}K.");
}
else
{
    Console.WriteLine("Entrada inválida. Por favor, digite um número válido para a temperatura em Celsius.");
}