using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Administration
{
    public class Teacher : Entity<Guid>
    {
        public Guid UserId { get; set; }
        public Guid SchoolClass {  get; set; }
    }
}
