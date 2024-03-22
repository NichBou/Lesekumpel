using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Administration
{
    public class StudentDto : EntityDto<Guid>
    {
        public Guid UserId { get; set; }
        public string QRCodeIdentifier { get; set; }
        public Guid SchoolClass {  get; set; }
    }
}
