namespace Compuertas_logicas
{
    public class Garage
    {
        private int A, B, C;

        public void AgregarEntrada(string nombre, int valor)
        {
            if (nombre == "A") A = valor;
            else if (nombre == "B") B = valor;
            else if (nombre == "C") C = valor;
        }

        public string abierto()
        {
            //  C pulsado, A y B en reposo
            if (C == 1 && A == 0 && B == 0) return "La puerta esta abierta";

            //  A, B y C pulsados
            if (A == 1 && B == 1 && C == 1) return "La puerta esta abierta";

            return "La puerta esta cerrada";
        }
    }
}