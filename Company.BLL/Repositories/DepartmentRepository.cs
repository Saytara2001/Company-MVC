using Company.BLL.Interfaces;
using Company.DAL.Contexts;
using Company.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BLL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        private readonly CompanyDpContext _context;

        public DepartmentRepository(CompanyDpContext context):base(context) 
        {
            _context = context;
        }

        //public int Create(Department department)
        //{
        //    _context.Set<Department>().Add(department);
        //    return _context.SaveChanges();
        //}

        //public int Delete(Department department)
        //{
        //    _context.Set<Department>().Remove(department);
        //    return _context.SaveChanges();
        //}

        //public Department Get(int? id)
        //    => _context.Set<Department>().Find(id);

        //public IEnumerable<Department> GetAll()
        //    => _context.Set<Department>().ToList();

        //public int Update(Department department)
        //{
        //    _context.Set<Department>().Update(department);
        //    return _context.SaveChanges();
        //}
    }
}
