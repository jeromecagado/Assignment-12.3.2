using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Assignment_12._3._2.Data
{
    public class LFCPlayerDataContext:DbContext
    {
        public LFCPlayerDataContext(DbContextOptions<LFCPlayerDataContext> options) : base(options)
        {

        }
        public DbSet<Models.LiverpoolPlayer> LiverpoolPlayers { get; set; }
    }
}
