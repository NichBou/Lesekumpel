using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class SymbolGroup : Entity<Guid>
    {
        public virtual ICollection<Symbol> Symbols { get; set; }
    }
}
