using Route.LC.DataAccess.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route.LC.DataAccess.Repositories
{
    // C# 12 .Net 8 Feature ==> Primary Constructor
    internal class DepartmentRepository(ApplicationDbContext _dbContext)
    {
        //private readonly ApplicationDbContext _dbContext = dbContext; // Inside scope

        //public DepartmentRepository(ApplicationDbContext dbContext) //1] Injection Object needed
        //{
        //    _dbContext = dbContext;
        //}

        // 1] Injection Object needed ==> here inside constructor
        // 2] LifeTime [Memory]


        // 5 CRUD Operations
        // GetAll
        // GetById
        public Department GetById(int id)
        {
            var department = _dbContext.Departments.Find(id);
            return department;
        }
        // Add
        // Update
        // Delete
    }
}
