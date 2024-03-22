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
        public SymbolGroup SymbolGroup { get; set; }

        public Guid? PreviousSymbolId { get; set; }
        public Symbol? PreviousSymbol { get; set; }
        public virtual ICollection<Symbol> Symbols { get; set; }
    }
}
