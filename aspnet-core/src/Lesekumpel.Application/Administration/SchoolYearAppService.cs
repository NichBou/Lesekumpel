using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Administration;

public class SelectedYearAppService : CrudAppService<SchoolYear, SchoolYearDto, Guid>
{
    public SelectedYearAppService(IRepository<SchoolYear, Guid> repository) : base(repository)
    {
    }
}
