using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NautiGO.Models;

namespace NautiGO.Data
{
    public class NautiGOContext : DbContext
    {
        public NautiGOContext (DbContextOptions<NautiGOContext> options)
            : base(options)
        {
        }

        public DbSet<NautiGO.Models.UserModel> UserModel { get; set; } = default!;
    }
}
