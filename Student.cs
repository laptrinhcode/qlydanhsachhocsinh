namespace BaiTapB2
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Student()
        {
        }

        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public void Xuat()
        {
            Console.WriteLine($"Id: {Id} - Name: {Name} - Age: {Age}");
        }
    }
}
