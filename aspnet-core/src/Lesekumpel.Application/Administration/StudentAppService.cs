using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Administration;

public class StudentAppService : CrudAppService<Student, StudentDto, Guid>
{
    public StudentAppService(IRepository<Student, Guid> repository) : base(repository)
    {
    }
}
