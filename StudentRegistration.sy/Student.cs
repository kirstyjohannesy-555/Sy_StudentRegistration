using System.Security;

namespace StudentRegistration.sy
{
    internal class Student
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty ;
        public string MiddleInitial { get; set; } = string.Empty;   
        public int Age { get; set; }
        public string Birthdate { get; set;}
        public string Course { get; set; } 
        public string Year {  get; set; }
        public string Address { get; set; } = string.Empty;
        public string Gender {  get; set; } = string.Empty;
        

        

    }

}