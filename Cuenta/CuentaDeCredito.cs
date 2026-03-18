using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuenta
{
    internal class CuentaDeCredito: CuentaBancaria
    {
        private int limiteCredito;
        private double tasaInteresAnual;

        public int LimiteCredito { get => limiteCredito; set => limiteCredito = value; }
        public double TasaInteresAnual { get => tasaInteresAnual; set => tasaInteresAnual = value; }
    }
}

