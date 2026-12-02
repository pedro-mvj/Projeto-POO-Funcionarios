using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX7
{
    public class FuncionarioGerente : Funcionario
    {
        private double bonus;
        private string area; 

        public double Bonus
        {
            get => bonus;

            set
            {
                if (value < 0)
                {
                    throw new Exception("Bônus não pode ter um valor negativo.");
                }
                bonus = value;
            }
        }

        public string Area
        {
            get => area;

            set 
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("A área de atuação do Funcionário Gerente não pode ser nula.");
                }
                area = value;
            }
        }

        public override double CalcularSalario()
        {
            return (Salario + bonus);
        }

        public override string ToString()
        {
            return base.ToString() + $" \tBônus: R${bonus:F2} \tÁrea que atua: {area}";
        }
    }
}
