using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Lesekumpel.Game;

public class SelectedWordAppService : CrudAppService<SelectedWord, SelectedWordDto, Guid>
{
    public SelectedWordAppService(IRepository<SelectedWord, Guid> repository) : base(repository)
    {
    }
}
