using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class SelectedWordDto : EntityDto<Guid>
    {
        public Guid Result { get; set; }
        public Guid Word { get; set; }
        public bool? PositionCorrect { get; set; }
        public bool? SyllablesCorrect { get; set; }
    }
}
