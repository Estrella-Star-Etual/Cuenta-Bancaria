using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuenta
{
    internal class CuentaTrajetaCreditooro:CuentaDeCredito
    {
        private float tasaInteresMensual;
        private float tasaComisionRetiro;

        public float TasaInteresMensual { get => tasaInteresMensual; set => tasaInteresMensual = value; }
        public float TasaComisionRetiro { get => tasaComisionRetiro; set => tasaComisionRetiro = value; }
    }
}
