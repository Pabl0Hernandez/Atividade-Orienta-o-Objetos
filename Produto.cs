
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetos

{
    public class Produto
    {
        public int Codigo { get; set; }
        public string? Nome { get; set; }
        public double Preco { get; set; }
        public int Estoque { get; set; }

        public void ValorEstoque()
        {
            Console.WriteLine($"Valor total em estoque: {Preco * Estoque}");
        }
    }
}
