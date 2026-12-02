using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX7
{
    public class FuncionarioFabrica : Funcionario
    {
        private double horaExtra;

        public double HoraExtra
        {
            get => horaExtra;

            set
            {
                if (value < 0)
                {
                    throw new Exception("Hora extra não pode ter um valor negativo.");
                }
                horaExtra = value;
            }
        }

        public override double CalcularSalario()
        {
            return Salario + horaExtra;
        }

        public override string ToString()
        {
            return base.ToString() + $" \tValor Horas Extras: R${horaExtra:F2}";
        }
    }
}
