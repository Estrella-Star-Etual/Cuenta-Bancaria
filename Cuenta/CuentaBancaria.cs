using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuenta
{
    internal class CuentaBancaria
    {
        private string numCuenta;
        private float saldo;

        public string NumCuenta { get => numCuenta; set => numCuenta = value; }
        public float Saldo { get => saldo; set => saldo = value; }
    }
}
