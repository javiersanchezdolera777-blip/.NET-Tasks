// STEP 1

var course1 = new Course("Maths", 5);
var student1 = new Student(1, "Javier", 20, new List<Course> {course1});

var course2 = new Course("Algorithms", 4);
var student2 = student1 with { Courses = new List<Course>(student1.Courses) {course2}};

Console.WriteLine($"{student2.Name} ahora tiene {student2.Courses.Count} cursos.");


// STEP 2

var instructor = new Instructor
{
    Name = "Florin",
    Department = "Computer Science",
    Email = "florin@gmail.com"
};

Console.WriteLine($"{instructor.Name} - {instructor.Department} - {instructor.Email}");

// STEP 3

List<string> students = new List<string>();

Console.WriteLine("Enter students name: (leave empty and press enter to finsih)");

while (true)
{
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
        break;
    
    students.Add(name);
}

Console.WriteLine("\n--- Students List ---");
foreach (var s in students)
{
    Console.WriteLine(s);
}

// STEP 4

Console.WriteLine("\n--- Step 4: Pattern Matching ---");

DisplayInfo(student2);    
DisplayInfo(course1);     
DisplayInfo(instructor); 
DisplayInfo("Hello World"); 
DisplayInfo(null);      

// STEP 5

Console.WriteLine("\n--- Step 5: Static Lambda ---");

var allCourses = new List<Course>
{
    new Course("Mathematics", 4),
    new Course("Physics", 3),
    new Course("Chemistry", 5),
    new Course("History", 2)
};

Func<List<Course>, List<Course>> filterHighCreditCourses = static courses => 
    courses.Where(c => c.Credits > 3).ToList();

var filteredCourses = filterHighCreditCourses(allCourses);

Console.WriteLine("Courses with more than 3 credits:");
foreach (var c in filteredCourses)
{
    Console.WriteLine($"- {c.Title} ({c.Credits} credits)");
}

void DisplayInfo(object obj)
{
    switch (obj)
    {
        case Student s when s.Courses != null: 
            Console.WriteLine($"Student:  {s.Name}, Courses: {s.Courses.Count}");
            break;
        
        case Course c:
            Console.WriteLine($"Course: {c.Title}, Credits:  {c.Credits}");
            break;
        
        case not null:
            Console.WriteLine("?Unknown type?");
            break;
        
        default:
            Console.WriteLine("Null object");
            break;
    }
    
}


public record Course(string Title, int Credits);
public record Student(int Id, string Name, int Age, List<Course> Courses);
public class Instructor
{
    public string Name {get; init;}
    public string Department {get; init;}
    public string Email {get; init;}
}



