using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class SymbolGroupDto : EntityDto<Guid>
    {
        public virtual ICollection<SymbolGroupDto> Symbols { get; set; }
    }
}
