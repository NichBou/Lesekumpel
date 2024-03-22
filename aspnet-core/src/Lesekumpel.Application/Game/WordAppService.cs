using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Game;

public class WordAppService : CrudAppService<Word, WordDto, Guid>
{
    public WordAppService(IRepository<Word, Guid> repository) : base(repository)
    {
    }
}
