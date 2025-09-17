namespace Sprint_1_Activity_3.Class;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int Grade { get; set; }

    public List<Student> Students = new List<Student>();

    public void StudentAdd(string name, int age, int grade)
    {
        int nextId = Students.Count + 1;
        Students.Add(new Student { Id = nextId, Name = name, Age = age, Grade = grade });
        Console.WriteLine("Student added successfully!");
        
    }

    public void StudentView(string name)
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("No students registered yet.");
            return;
        }

        Student student = null;

        foreach (var s in Students)
        {
            if (s.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                student = s;
                break;
            }
        }

        if (student != null)
        {
            Console.WriteLine($"Name => {student.Name}, Age => {student.Age}, Grade => {student.Grade}");
        }
        else
        {
            Console.WriteLine($"Student '{name}' not found.");
        }
    }
}