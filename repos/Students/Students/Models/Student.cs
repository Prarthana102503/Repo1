using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Students.Models
{
	public class Student
	{
		[Key]
		public int StudentID { get; set; }
		public string? StudentName { get; set; }
		public string? Gender { get; set; }
		public string? StudentEmail { get; set; }
		public int StudentPhoneNo { get; set; }

		[ForeignKey("Department")]
		public int DepartmentID { get; set; }

		public Department Department { get; set; }
	}
}
