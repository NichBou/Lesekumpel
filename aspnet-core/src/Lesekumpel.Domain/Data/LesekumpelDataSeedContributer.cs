using Lesekumpel.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;

namespace Lesekumpel.Data
{
    public class LesekumpelDataSeedContributer : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<SymbolGroup, Guid> _symbolGroupRepository;
        private readonly IRepository<Symbol, Guid> _symbolRepository;
        private readonly ICurrentTenant _currentTenant;

        public LesekumpelDataSeedContributer(
            IRepository<SymbolGroup, Guid> symbolGroupRepository,
            IRepository<Symbol, Guid> symbolRepository, ICurrentTenant currentTenant)
        {
            _symbolGroupRepository = symbolGroupRepository;
            _symbolRepository = symbolRepository;
            _currentTenant = currentTenant;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _symbolRepository.CountAsync() > 0)
                return;

            /*  Symbol Groups  */
            var iutGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var elfGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var oagdGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var rnmsGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var eiAuEuIeGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var pbGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var jGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var wzGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var hkGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var cSchGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var vSpStChGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var aeAeuGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var oeUeGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var pfTzSsCkGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var yxQuGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());
            var nkNgGroup = await _symbolGroupRepository.InsertAsync(new SymbolGroup());

            /*  Symbols  */
            var iSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "i",
                SymbolGroupId = iutGroup.Id,
                PreviousSymbolId = null
            });
            var uSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "u",
                SymbolGroupId = iutGroup.Id,
                PreviousSymbolId = iSymbol.Id
            });
            var tSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "t",
                SymbolGroupId = iutGroup.Id,
                PreviousSymbolId = uSymbol.Id
            });
            var eSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "e",
                SymbolGroupId = elfGroup.Id,
                PreviousSymbolId = null
            });
            var lSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "l",
                SymbolGroupId = elfGroup.Id,
                PreviousSymbolId = eSymbol.Id
            });
            var fSymbol = await _symbolRepository.InsertAsync(new Symbol
            {
                Characters = "f",
                SymbolGroupId = elfGroup.Id,
                PreviousSymbolId = lSymbol.Id
            });
            
            using (_currentTenant.Change(context?.TenantId))
            {
            }
        }
    }
}