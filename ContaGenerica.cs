using System;

namespace Atividade_Orientação_Objetos
{
    public class ContaGenerica
    {
        public string? Banco { get; set; }
        public string? Agencia { get; set; }
        public string? Conta { get; set; }
        public int Saldo { get; set; }

        public ContaGenerica(string? banco, string? agencia, string? conta, decimal SaldoInicial = 0)
        {
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Saldo = (int)SaldoInicial;
        }

        public void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                Saldo += (int)valor;
                Console.WriteLine($"Depósito de R${valor} realizado com sucesso.");
            }
            else
            {
                Console.WriteLine("Valor inválido para depósito.");
            }
        }

        public void Sacar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= (int)valor;
                Console.WriteLine($"Saque de R${valor} realizado com sucesso.");
            }
            else
            {
                Console.WriteLine("Saque inválido ou saldo insuficiente.");
            }
        }

        internal void Exibir()
        {
            Console.WriteLine($"Banco: {Banco}\nAgência: {Agencia}\nConta: {Conta}\nSaldo: {Saldo:C}\n");
        }
    }


    public class ContaCorrente : ContaGenerica
    {
        public int Limite { get; set; }

        public ContaCorrente(string? banco, string? agencia, string? conta, decimal saldoInicial, int limite)
            : base(banco, agencia, conta, saldoInicial)
        {
            Limite = limite;
        }

        public new void Sacar(decimal valor)
        {
            if (valor > 0 && valor <= (Saldo + Limite))
            {
                Saldo -= (int)valor;
                Console.WriteLine($"Saque de R${valor} realizado com sucesso (com limite).");
            }
            else
            {
                Console.WriteLine("Saque inválido ou acima do limite disponível.");
            }
        }

        internal new void Exibir()
        {
            base.Exibir();
            Console.WriteLine($"Limite: {Limite:C}\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente conta1 = new ContaCorrente("Banco do Brasil", "001", "12345-6", 1000, 500);
            ContaCorrente conta2 = new ContaCorrente("Caixa", "002", "23456-7", 200, 300);
            ContaCorrente conta3 = new ContaCorrente("Nubank", "003", "34567-8", 0, 1000);

            conta1.Depositar(250);
            conta2.Sacar(400);
            conta3.Sacar(900);

            conta1.Exibir();
            conta2.Exibir();
            conta3.Exibir();
        }
    }
}
