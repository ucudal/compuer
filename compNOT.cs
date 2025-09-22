namespace Compuertas_logicas
{
    public class CompuertaNot
    {
        private int entrada = -1;

        public void AgregarEntrada(string nombre, int valor)
        {
            entrada = valor;
        }

        public int Calcular()
        {
            if (entrada == 0) return 1;
            return 0;
        }
    }
}