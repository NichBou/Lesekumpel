using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class SymbolResultDto : EntityDto<Guid>
    {
        public Guid Student {  get; set; }
        public Guid Symbol { get; set; }
        public Guid DifficultyLevel { get; set; }
    }
}
