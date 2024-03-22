using AutoMapper;
using Lesekumpel.Administration;
using Lesekumpel.Game;

namespace Lesekumpel;

public class LesekumpelApplicationAutoMapperProfile : Profile
{
    public LesekumpelApplicationAutoMapperProfile()
    {
        CreateMap<SchoolClass, SchoolClassDto>();
        CreateMap<SchoolYear, SchoolYearDto>();
        CreateMap<Student, StudentDto>();
        CreateMap<Teacher, TeacherDto>();

        CreateMap<SelectedWord, SelectedWordDto>();
        CreateMap<Symbol, SymbolDto>();
        CreateMap<SymbolGroup, SymbolGroupDto>();
        CreateMap<SymbolResult, SymbolResultDto>();
        CreateMap<Word, WordDto>();
    }
}
