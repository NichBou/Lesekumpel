using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Administration
{
    public class SchoolClassDto : EntityDto<Guid>
    {
        public string Name { get; set; }
        public Guid SchoolYear { get; set; }
    }
}
