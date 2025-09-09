namespace EFAssignment1
{
    public class Student
    {
        public int Id { get; set; }   // Convention: EF will treat Id as PK
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
    }
}
