using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace TodoWeb.DataAccess.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Course?> GetCoursebyName(string courseName)
        {
            return await _dbContext.Course.SingleOrDefaultAsync(Course => Course.Name == courseName);
        }
    }
}
