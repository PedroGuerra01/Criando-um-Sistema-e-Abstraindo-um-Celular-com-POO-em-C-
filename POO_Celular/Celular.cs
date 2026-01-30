using System;

namespace POO_Celular
{
    class Celular
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        private int bateria;
        private bool ligado;

        public Celular(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
            bateria = 100;
            ligado = false;
        }

        public void Ligar()
        {
            if (!ligado)
            {
                ligado = true;
                Console.WriteLine($"{Marca} {Modelo} está ligado.");
            }
            else
            {
                Console.WriteLine($"{Marca} {Modelo} já está ligado.");
            }
        }

        public void Desligar()
        {
            if (ligado)
            {
                ligado = false;
                Console.WriteLine($"{Marca} {Modelo} está desligado.");
            }
            else
            {
                Console.WriteLine($"{Marca} {Modelo} já está desligado.");
            }
        }

        public void FazerLigacao(string numero)
        {
            if (ligado && bateria > 0)
            {
                Console.WriteLine($"Ligando para {numero}...");
                bateria -= 10;
            }
            else if (!ligado)
            {
                Console.WriteLine("O celular está desligado. Ligue-o antes de fazer uma ligação.");
            }
            else
            {
                Console.WriteLine("Bateria fraca. Carregue o celular antes de ligar.");
            }
        }

        public void EnviarMensagem(string numero, string mensagem)
        {
            if (ligado && bateria > 0)
            {
                Console.WriteLine($"Enviando mensagem para {numero}: {mensagem}");
                bateria -= 5;
            }
            else if (!ligado)
            {
                Console.WriteLine("O celular está desligado. Ligue-o antes de enviar uma mensagem.");
            }
            else
            {
                Console.WriteLine("Bateria fraca. Carregue o celular antes de enviar mensagem.");
            }
        }

        public void CarregarBateria()
        {
            bateria = 100;
            Console.WriteLine("Bateria carregada!");
        }

        public void MostrarStatus()
        {
            Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Ligado: {ligado}, Bateria: {bateria}%");
        }
    }
}
