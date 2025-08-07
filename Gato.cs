using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetos
{
    public class Gato : Animal
    {
        public string? Nome { get; set; }
        public Gato(string especie, string nome)
        {
            this.Especie = especie;
            this.Nome = nome;
        }
    }
}