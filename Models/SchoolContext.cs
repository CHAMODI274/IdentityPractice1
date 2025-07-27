using Microsoft.EntityFrameworkCore;

namespace IdentityPractice.Models
{
    public class SchoolContext : DbContext // DbContext to access the data folder
    /* DbContext - is the parent class which is available in the data folder. */
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }
        /* here 'SchoolContext' is a Constructor. exactly the same class name using to create a method. this is a empty method.
        In this constructor we have 'DbContextOptions'. What is this 'DbContextOptions' means ? 
                - When you are using a database, to connect the data to the database we have use this DbContextOptions.
                so where we can find this DbContextOptions is inside the SchoolContext.  
                
        ### And also we are going to inherit this entire constructor from the base class's base constructor.*/


        // Sent data to the database
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
    }
}