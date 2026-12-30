using System;

namespace Agropecuaria
{
    // Un motivo claro por el que no se puede hacer algo. El mensaje se muestra tal cual al usuario.
    class clsAvisoException : Exception
    {
        public clsAvisoException(string mensaje) : base(mensaje) { }
    }
}
