using BTStudent_Buoi2;

List<Student> students = new List<Student>
{
    new Student(1, "Phan Manh Tien", 19),
    new Student(2, "Trieu Vu Pham", 21),
    new Student(3, "The Hung", 19),
    new Student(4, "Nghiem Son Hoang", 18),
    new Student(5, "An Khanh Huy", 18)
};

//a
Console.WriteLine("a. Danh sach hoc sinh");
students.ForEach(s => Console.WriteLine(s));

//b
Console.WriteLine("\nb. Hoc sinh co do tuoi tu 15 den 18");
var b = students.Where(s => s.Age >= 15 && s.Age <= 18);
foreach (var s in b)
{
    Console.WriteLine(s);
}

//c
Console.WriteLine("\nc. Hoc sinh co ten bat dau bang chu \"A\"");
var c = students.Where(s => !string.IsNullOrEmpty(s.Name) && s.Name.StartsWith("A"));
foreach (var s in c)
{
    Console.WriteLine(s);
}

//d
Console.WriteLine("\nd. Tinh tong tuoi cua cac hoc sinh");
int d = students.Sum(s => s.Age);
Console.WriteLine($"Tong tuoi: {d}");

//e
Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat");
int e = students.Max(s => s.Age);
var oldestStudents = students.Where(s => s.Age == e);
foreach (var s in oldestStudents)
{
    Console.WriteLine(s);
}

//f
Console.WriteLine("\nf. Danh sach sap xep theo tuoi tang dan");
var f = students.OrderBy(s => s.Age);
foreach (var s in f)
{
    Console.WriteLine(s);
}










