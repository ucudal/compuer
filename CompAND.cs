
namespace Compuertas_logicas
{
    public class CompuertaAnd
    {
        private int entrada1 = -1;
        private int entrada2 = -1;

        public void AgregarEntrada(string nombre, int valor)
        {
            if (nombre == "A") entrada1 = valor;
            else if (nombre == "B") entrada2 = valor;
        }

        public int Calcular()
        {
            if (entrada1 == 1 && entrada2 == 1) return 1;
            return 0;
        }
    }
}
