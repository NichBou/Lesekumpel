using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Administration;

public class SchoolClassAppService : CrudAppService<SchoolClass, SchoolClassDto, Guid>
{
    public SchoolClassAppService(IRepository<SchoolClass, Guid> repository) : base(repository)
    {
    }
}
