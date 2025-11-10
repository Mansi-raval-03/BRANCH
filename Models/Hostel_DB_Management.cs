using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace MR_Practical_Test.Models
{
    public class Hostel_DB_Management : DbContext
    {
        public Hostel_DB_Management() : base("Hostel_DB")
        {
            
        }
        public DbSet<Hostel_Management_Model> hostel_Management_Models { get; set; }
        public DbSet<Allocation> Allocations { get; internal set; }
    }
}