using CmOutReachPortal.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CmOutReachPortal.Infra.Data.ContextDB
{
    public class CmOutReachPortalDbContext : DbContext
    {
        private IConfiguration _Configuration;

        public CmOutReachPortalDbContext(DbContextOptions options, IConfiguration configuration) : base(options)
        {
            _Configuration = configuration;
        }

        //public DbSet<Course> Courses { get; set; }
        //public DbSet<Book> Books { get; set; }
        //public DbSet<Analyst> Analysts { get; set; }

        internal IQueryable<T> GetTable<T>()
        {
            throw new NotImplementedException();
        }
        public string GetConn(string type)
        {
            string conn = "";
            if (type == "ClientDatabase")
            {
                conn = GetDecryptedData(_Configuration["ConnectionStrings:ClientDatabase"].ToString());
            }

            return conn;

        }
        public string GetDecryptedData(string DecryptString)
        {
            Byte[] b = Convert.FromBase64String(DecryptString);
            return System.Text.ASCIIEncoding.ASCII.GetString(b);
        }
    }
}
