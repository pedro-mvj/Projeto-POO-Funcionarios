using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX7
{
    public class FuncionarioVendedor : Funcionario
    {
        private double metaVendaMes;
        private double vendaMes;
        private int porcentagemSobreVendas;

        public double MetaVendaMes
        {
            get => metaVendaMes;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("A meta de vendas por mês não pode ser negativa ou zero.");

                }
                metaVendaMes = value;
            }
        }

        public double VendaMes
        {
            get => vendaMes;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("As vendas nesse mês não podem ser negativas");

                }
                vendaMes = value;
            }
        }

        public int PorcentagemSobreVendas
        {
            get => porcentagemSobreVendas;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("A porcentagem sobre vendas não pode ser negativa ou zero.");

                }
                porcentagemSobreVendas = value;
            }
        }

        public override double CalcularSalario()
        {
            if (VendaMes >= MetaVendaMes)
            {
                return (Salario + (VendaMes * ((Double)PorcentagemSobreVendas / 100.0)));
            }
            else
            {
                return Salario;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $" \tMeta de vendas do mês: R${metaVendaMes:F2} \tVendas do mês: R${vendaMes:F2} \tPorcentagem sobre vendas: {porcentagemSobreVendas}%";
        }
    }
}
