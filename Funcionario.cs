using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace EX7
{
    public class Funcionario
    {
        private int codigo;
        private string nome;
        private double salario;

        public int Codigo
        {
            get => codigo;
            set
            {
                if (value <=0)
                {
                    throw new ArgumentException("Código não pode ser negativo ou zero.");
                    
                }
                codigo = value;
            }
        }

        public string Nome
        {
            get => nome;

            set
            {
                if (string.IsNullOrEmpty(value)) 
                {
                    throw new ArgumentException("Nome não pode estar vazio.");
                }

                nome = value;
            }
        }

        public double Salario
        {
            get => salario;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Salário não pode ser negativo ou zero.");
                }

                salario = value;
            }
        }

       public virtual double CalcularSalario()
        {
            return salario;
        }

        public override string ToString()
        {
            return $"Código: {Codigo} \tNome: {Nome} \tSalario: R${CalcularSalario():F2}";
        }
    }
}
