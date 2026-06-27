using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class RolePrivilegeService : IRolePrivilegeService
    {
        private const string TypeId = "RolePrivilege";

        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<Privilege> _privilegeRepository;
        private readonly IRepository<PrivilegeDetail> _privilegeDetailRepository;
        public RolePrivilegeService(IRepository<Role> roleRepository, IRepository<Privilege> privilegeRepository,
            IRepository<PrivilegeDetail> privilegeDetailRepository)
        {
            _roleRepository = roleRepository;
            _privilegeRepository = privilegeRepository;
            _privilegeDetailRepository = privilegeDetailRepository;
        }
        public async Task AddRoleAsync(Role role)
        {
            using var transaction = _roleRepository.BeginTransaction();
            _roleRepository.Add(role);
            await _roleRepository.SaveChangesAsync();
            transaction.Commit();
        }
        public async Task UpdateRoleAsync(Role role)
        {
            using var transaction = _roleRepository.BeginTransaction();
            await _roleRepository.SaveChangesAsync();
            transaction.Commit();
        }

        public async Task AddPrivilegesAsync(List<Privilege> privileges)
        {
            using var transaction = _privilegeRepository.BeginTransaction();
            _privilegeRepository.AddRange(privileges);
            await _privilegeRepository.SaveChangesAsync();
            transaction.Commit();
        }

        public async Task AddPrivilegeDetailAsync(List<PrivilegeDetail> privilegeDetail)
        {
            using var transaction = _privilegeDetailRepository.BeginTransaction();
            _privilegeDetailRepository.AddRange(privilegeDetail);
            await _privilegeDetailRepository.SaveChangesAsync();
            transaction.Commit();
        }

        public async Task DeletePrivilegesAsync(List<Privilege> privileges)
        {
            using var transaction = _privilegeRepository.BeginTransaction();
            _privilegeRepository.RemoveRange(privileges);
            await _privilegeRepository.SaveChangesAsync();
            transaction.Commit();
        }

        public async Task DeletePrivilegeDetailAsync(List<PrivilegeDetail> privilegeDetail)
        {
            using var transaction = _privilegeDetailRepository.BeginTransaction();
            _privilegeDetailRepository.RemoveRange(privilegeDetail);
            await _privilegeDetailRepository.SaveChangesAsync();
            transaction.Commit();
        }

    }
}
