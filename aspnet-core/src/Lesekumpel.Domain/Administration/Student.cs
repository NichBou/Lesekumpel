using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Administration
{
    public class Student : Entity<Guid>
    {
        public Guid UserId { get; set; }
        public string QRCodeIdentifier { get; set; }
        public Guid SchoolClass {  get; set; }
    }
}
