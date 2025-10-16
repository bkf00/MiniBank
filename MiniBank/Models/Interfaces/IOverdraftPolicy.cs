using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBank.Models.Interfaces
{
    internal interface IOverdraftPolicy
    {
        decimal OverdraftLimit { get; }
    }
}
