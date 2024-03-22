using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Game;

public class SymbolAppService : CrudAppService<Symbol, SymbolDto, Guid>
{
    public SymbolAppService(IRepository<Symbol, Guid> repository) : base(repository)
    {
    }
}
