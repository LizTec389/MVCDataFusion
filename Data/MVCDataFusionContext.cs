using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCDataFusion.Models;

namespace MVCDataFusion.Data
{
    public class MVCDataFusionContext : DbContext
    {
        public MVCDataFusionContext (DbContextOptions<MVCDataFusionContext> options)
            : base(options)
        {
        }

        public DbSet<MVCDataFusion.Models.DataItem> DataItems { get; set; } = default!;
    }
}
