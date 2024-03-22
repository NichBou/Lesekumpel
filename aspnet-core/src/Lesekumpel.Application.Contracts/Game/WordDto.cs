using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Lesekumpel.Game
{
    public class WordDto : EntityDto<Guid>
    {
        public string TextString { get; set; }
        public int SyllablesCount { get; set; }
        public string SoundFilename { get; set; }
        public string PictureFilename { get; set; }
    }
}
