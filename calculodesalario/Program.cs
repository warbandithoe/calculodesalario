using System;

class Program
{
    static void Main()
    {
        Console.Write("Seleccione el tipo de empleado (1: Tiempo completo, 2: Medio tiempo): ");
        string tipo = Console.ReadLine();

        decimal salarioBruto = 0m;

        if (tipo == "1")
        {
            Console.Write("Ingrese el salario base: ");
            salarioBruto = decimal.Parse(Console.ReadLine());
        }
        else if (tipo == "2")
        {
            Console.Write("Ingrese el sueldo por hora: ");
            decimal sueldoHora = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese las horas trabajadas: ");
            decimal horas = decimal.Parse(Console.ReadLine());

            salarioBruto = sueldoHora * horas;
        }
        else
        {
            Console.WriteLine("Opción inválida.");
            return;
        }

        decimal salarioNeto = CalcularSalarioNeto(salarioBruto);

        Console.WriteLine($"Salario neto después de impuestos y bono: {salarioNeto}");
    }

    static decimal CalcularSalarioNeto(decimal salarioBruto)
    {
        decimal impuestos = salarioBruto * 0.18m;
        decimal bono = salarioBruto * 0.05m;
        return salarioBruto - impuestos + bono;
    }
}
