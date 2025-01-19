using System;

namespace Dixatrix.Fiscal
{
    [Serializable]
    public sealed class FiscalException : Exception
    {
        public string Code => code;

        private readonly string code;

        public FiscalException(string code, string message) : base(message)
        {
            this.code = code;
        }
    }
}
