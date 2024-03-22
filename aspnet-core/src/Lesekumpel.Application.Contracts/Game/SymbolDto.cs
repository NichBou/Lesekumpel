using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class SymbolDto : EntityDto<Guid>
    {
        public string Characters { get; set; }

        public Guid SymbolGroupId { get; set; }
        public SymbolGroupDto SymbolGroup { get; set; }

        public Guid? PreviousSymbolId { get; set; }
        public SymbolGroupDto PreviousSymbol { get; set; }
        public virtual ICollection<SymbolGroupDto> Symbols { get; set; }
    }
}
