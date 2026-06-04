using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Model;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class ApiContext : DbContext
    {
        public DbSet<ApiModel> Api { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionSting = "Server=localhost;User=root;Password=18112003;Database=DataTest";

            optionsBuilder.UseMySql(connectionSting, ServerVersion.AutoDetect(connectionSting));
        }
    }
}