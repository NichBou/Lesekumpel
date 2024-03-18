using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class Symbol : Entity<Guid>
    {
        public string Characters { get; set; }
        public Guid SymbolGroupId { get; set; }
        public Guid PreviousSymbol { get; set; }
    }
}
