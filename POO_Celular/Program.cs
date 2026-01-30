using System;

namespace POO_Celular
{
    class Program
    {
        static void Main()
        {
            Celular meuCelular = new Celular("Samsung", "Galaxy S23");

            meuCelular.MostrarStatus();
            meuCelular.Ligar();
            meuCelular.FazerLigacao("11999999999");
            meuCelular.EnviarMensagem("11999999999", "Olá, tudo bem?");
            meuCelular.MostrarStatus();
            meuCelular.Desligar();
            meuCelular.CarregarBateria();
            meuCelular.MostrarStatus();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
