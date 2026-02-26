using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AppAssignment;

namespace WebApplication1.Data
{
    public class WebApplication1Context : DbContext
    {
        public WebApplication1Context (DbContextOptions<WebApplication1Context> options)
            : base(options)
        {
        }

        public DbSet<AppAssignment.INSTRUCTOR> INSTRUCTOR { get; set; } = default!;
        public DbSet<AppAssignment.STUDENT> STUDENT { get; set; } = default!;
        public DbSet<AppAssignment.CLASS> CLASS { get; set; } = default!;
    }
}
