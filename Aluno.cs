
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetos

{
    public class Aluno
    {
        public int RM { get; set; }
        public string? Nome { get; set; }
        public DateOnly Nascimento { get; set; }
        public string? Email { get; set; }
    }
}
