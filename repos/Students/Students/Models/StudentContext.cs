using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;



namespace Students.Models
{
	public class StudentContext : DbContext
	{
		public DbSet<Student> Student { get; set; }
		public DbSet<Department> Department { get; set; }
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(@"Data Source=localhost\sqlexpress;Initial Catalog=Student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
		}
		
	}
}
