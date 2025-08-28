using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFsession1
{
    internal class Student
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }

        public string Address { get; set; }

        public int Age { get; set; }

        public int Dep_id { get; set; }

        public Department Stud_Department { get; set; }

        public ICollection<stud_course> stud_Courses { get; set; }

    }

    internal class Course
    {
        public int Id { get; set; }
        public int duration { get; set; }   
        public string name { get; set; }
        public string description { get; set; }
        public int topic_id {  get; set; }

        public Topic course_topic { get; set; }
      
        public ICollection<stud_course> stud_Courses { get; set; }

        public ICollection<Course_inst> course_Instructors { get; set; }



    }

    internal class stud_course
    {
        public int StudentId { get; set; }
        public Student student { get; set; }
        public int CourseId { get; set; }
        public Course course { get; set; }
        public float Grade { get; set; }
       

    }

    internal class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Course> Courses { get; set; }
    }

    internal class Department
    {
        public int Id { get; set; }

        public string name { get; set; }

        public DateTime Hiringdate { get; set; }

        public int? Ins_id {  get; set; }

        public ICollection<Student> dep_students { get; set; }

        public ICollection<Instructor> instructors { get; set; }
        public Instructor Manager_ins { get; set; }
    }

    internal class Instructor
    {
        public int Id { get; set; }
        public string name { get; set; }
        public double bouns {  get; set; }
        public double Salary { get; set; }
        public string Adress { get; set; }
        public int hourRate { get; set; }

        public int? department_id { get; set;}
        public Department department { get; set; }
        public Department Managed_department { get; set; }
       
        public ICollection<Course_inst> inst_courses { get; set; }

    }
    internal class Course_inst
    {
        public int inst_Id { get; set; }
        public int CourseID { get; set; }
        public float evaluate { get; set; }

        public Course course { get; set; }
        public Instructor Instructor  { get; set; }

    }


}
