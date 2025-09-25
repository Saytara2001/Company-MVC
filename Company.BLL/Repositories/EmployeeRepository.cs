using Company.BLL.Interfaces;
using Company.DAL.Contexts;
using Company.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BLL.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        private readonly CompanyDpContext _context;

        public EmployeeRepository(CompanyDpContext context):base(context)
        {
            _context = context;
        }

        public Task<IEnumerable<Employee>> GetEmployeesByDepartmentName(string departmentName)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Employee>> Search(string departmentName)
            => await _context.Set<Employee>().Where(E => E.Name.Contains(departmentName)).ToListAsync();
    }
}
