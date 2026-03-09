using System;
using System.Collections.Generic;
using System.Text;

namespace Students.Models
{
	public class Department
	{
		public int DepartmentID { get; set; }

		public string? DepartmentName { get; set; }

		public string? DepartmentLoc { get; set; }

		public ICollection<Student> studentsList { get; set; }
	}
}
