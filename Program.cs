using Compuertas_logicas;

class Program
{
    static void Main()
    {
        
        CompuertaAnd and = new CompuertaAnd();
        and.AgregarEntrada("A", 1); 
        and.AgregarEntrada("B", 1);
        int resultadoAnd = and.Calcular();
        Console.WriteLine($"AND(A=1,B=1) = {resultadoAnd}");

        CompuertaOr or = new CompuertaOr();
        or.AgregarEntrada("A", 0); 
        or.AgregarEntrada("B", 1); 
        int resultadoOr = or.Calcular();
        Console.WriteLine($"OR(A=0,B=1) = {resultadoOr}");

        CompuertaNot not = new CompuertaNot();
        not.AgregarEntrada("A", 1); 
        int resultadoNot = not.Calcular();
        Console.WriteLine($"NOT(A=1) = {resultadoNot}");

        Garage garage = new Garage();
        garage.AgregarEntrada("A", 0); 
        garage.AgregarEntrada("B", 0); 
        garage.AgregarEntrada("C", 1); 
        string resultadoGarage = garage.abierto();
        Console.WriteLine($"Garage con A=0,B=0,C=1 → {resultadoGarage}");

        // Casos de prueba 
        Console.WriteLine("\n--- Casos de prueba AND ---");
        for (int a = 0; a <= 1; a++)
        {
            for (int b = 0; b <= 1; b++)
            {
                CompuertaAnd pruebaAnd = new CompuertaAnd();
                pruebaAnd.AgregarEntrada("A", a);
                pruebaAnd.AgregarEntrada("B", b);
                Console.WriteLine($"AND({a},{b}) = {pruebaAnd.Calcular()}");
            }
        }

        Console.WriteLine("\n--- Casos de prueba OR ---");
        for (int a = 0; a <= 1; a++)
        {
            for (int b = 0; b <= 1; b++)
            {
                CompuertaOr pruebaOr = new CompuertaOr();
                pruebaOr.AgregarEntrada("A", a);
                pruebaOr.AgregarEntrada("B", b);
                Console.WriteLine($"OR({a},{b}) = {pruebaOr.Calcular()}");
            }
        }

        Console.WriteLine("\n--- Casos de prueba NOT ---");
        for (int a = 0; a <= 1; a++)
        {
            CompuertaNot pruebaNot = new CompuertaNot();
            pruebaNot.AgregarEntrada("A", a);
            Console.WriteLine($"NOT({a}) = {pruebaNot.Calcular()}");
        }

        //  Casos de prueba Garage
        Console.WriteLine("\n--- Casos de prueba Garage ---");
        for (int A = 0; A <= 1; A++)
        {
            for (int B = 0; B <= 1; B++)
            {
                for (int C = 0; C <= 1; C++)
                {
                    Garage g = new Garage();
                    g.AgregarEntrada("A", A);
                    g.AgregarEntrada("B", B);
                    g.AgregarEntrada("C", C);
                    Console.WriteLine($"Garage con A={A},B={B},C={C} → {g.abierto()}");
                }
            }
        }
    }
}