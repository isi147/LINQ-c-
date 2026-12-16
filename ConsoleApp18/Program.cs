namespace ConsoleApp18
{
    public class Student
    {

        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthday { get; set; }
        public int Score { get; set; }
        public Student(string name, string surname, DateTime birthday, int score)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Score = score;
        }
        public Student()
        {
            Name = "No name";
            Surname = "No Surname";
            Birthday = new DateTime();
            Score = 0;
        }
        public override string ToString()
        {
            return $"Name:{Name}\nSurname:{Surname}\nBirthday:{Birthday.ToShortDateString()}\nScore:{Score}";
        }
    }
    internal class Program
    {
        static void Print(Student student)
        {
            Console.WriteLine(student);
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student("Nazim","Nazimli",new DateTime(1997,4,3),5),
                new Student("Nazim", "Nazimli", new DateTime(1997, 4, 3), 5),
                new Student("Elvin", "Memmedov", new DateTime(1998, 7, 12), 4),
                new Student("Rashad", "Aliyev", new DateTime(1996, 2, 21), 3),
                new Student("Nigar", "Hasanova", new DateTime(2000, 5, 15), 5),
                new Student("Aysel", "Huseynova", new DateTime(1999, 9, 8), 4),
                new Student("Orxan", "Quliyev", new DateTime(1997, 11, 23), 3),
                new Student("Murad", "Ibrahimov", new DateTime(1995, 6, 17), 5),
                new Student("Leyla", "Mammadova", new DateTime(2001, 3, 29), 4),
                new Student("Kamran", "Ismayilov", new DateTime(1998, 8, 14), 2),
                new Student("Gunel", "Abdullayeva", new DateTime(1999, 12, 5), 5),
                new Student("Tural", "Hasanov", new DateTime(1996, 4, 19), 3),
                new Student("Amin", "Rustamov", new DateTime(2000, 10, 11), 4),
                new Student("Samir", "Karimov", new DateTime(1997, 1, 26), 5),
                new Student("Lala", "Jafarova", new DateTime(2002, 6, 9), 3),
                new Student("Farid", "Suleymanov", new DateTime(1995, 9, 30), 4),
                new Student("Aygun", "Mammadli", new DateTime(1998, 12, 16), 2),
                new Student("Rauf", "Tagiyev", new DateTime(1999, 7, 4), 5),
                new Student("Sevda", "Aliyeva", new DateTime(2001, 2, 18), 4),
                new Student("Emin", "Veliyev", new DateTime(1996, 5, 22), 3),
                new Student("Emin", "Veliyev", new DateTime(1996, 5, 22), 3),
                new Student("Zaur", "Babayev", new DateTime(1997, 10, 7), 1)
            };


            //foreach (var student in students)
            //{
            //    Console.WriteLine(student);
            //}
            /////ForEach() - collection uzerinde 1 setirde gezmek ucun lazim olan LINQ metodudur
            //students.ForEach(Print);  //Action qebul eden yere funksiya gondererek
            //students.ForEach(delegate (Student student) { Console.WriteLine(student);});//Action qebul eden yere bir basa Anonim funksiya gondererek
            //students.ForEach(s => Console.WriteLine(s));//Action qebul eden yere Lambda expresssssion gondererek  



            /////Find()  - collection gezerek 1 elementi axrtarmaga seratir yaradir

            //Student student1 = new Student();
            //foreach (Student student in students)
            //{
            //    if (student.Name=="Emin" && student.Surname=="Veliyev")
            //    {
            //        student1 = student;
            //    }
            //}
            //Console.WriteLine(student1);

            //var student = students.Find(s => s.Name == "Emin" && s.Surname == "Veliyev");
            //Console.WriteLine(student);



            /////FindAll()  - collection gezerek 1 den cox elementi axrtarmaga seratir yaradir
            ///ve geriye Collection qaytarrir


            //List<Student> students1 = new List<Student>();
            //foreach (Student student in students)
            //{
            //    if (student.Name == "Emin" && student.Surname == "Veliyev")
            //    {
            //        students1.Add(student);
            //    }
            //}
            //foreach (Student student in students1)
            //{
            //    Console.WriteLine(student);
            //}



            //var students1 = students.FindAll(student => student.Name == "Emin" && student.Surname == "Veliyev");
            //students1.ForEach(s => Console.WriteLine(s));


            // Count()  - verdiymiz sertlere uygun olan elementlei sayir

            //int count = 0;
            //foreach (var student in students)
            //{
            //    if (student.Name == "Emin" && student.Surname == "Veliyev")
            //    {
            //        count += 1;
            //    }
            //}
            //Console.WriteLine(count);


            //Console.WriteLine(students.Count(student => student.Name == "Emin" && student.Surname == "Veliyev"));

            //Console.WriteLine(students.Count(student=>student.Score>4));
            //Console.WriteLine(students.Count(student=>student.Surname.Contains("l")));


            //First - eger axtarilan element tapilarsa qaytarir tapilmasa exception atir

            //Console.WriteLine(students.First(student=> student.Score==7));
            //FirstOrDefault

            //Console.WriteLine(students.FirstOrDefault(student => student.Score == 7));
            //Console.WriteLine(students.FirstOrDefault(student => student.Score == 7, new Student()));

            //LastOrDefault
            //Console.WriteLine(students.LastOrDefault(student => student.Score == 2));
            //Console.WriteLine(students.LastOrDefault(student => student.Score == 7, new Student()));
            //SingleOrDefault

            //Console.WriteLine(students.SingleOrDefault(student => student.Score == 1));




            //Select - istenilen propertini ve ya propertileri secmek ucun istifade olunur LINQ

            //List<string> names = new List<string>();

            //foreach (var student in students)
            //{
            //    names.Add(student.Name);
            //}

            //foreach (var name in names)
            //{
            //    Console.WriteLine(name);
            //}


            //var names = students.Select(s => s.Name+" "+s.Surname).ToList();
            //names.ForEach(s => Console.WriteLine(s));


            //Mene Telebelerin adlari ve soyadlari gelmelidir hansi telbelerki onlarin score - u 3 den yuxaridir
            //ve hansi tebelerki adlarinda 1 eded a herifi istifade olunub

            //List<string> names = new List<string>();
            //List<string> lastVersionNames = new List<string>();
            //foreach (Student student in students)
            //{
            //    if (student.Score > 3)
            //    {
            //        names.Add(student.Name + " " + student.Surname);
            //    }
            //}

            //foreach (string name in names)
            //{
            //    if (name != null && name.Count(c => c == 'a') == 1)
            //    {
            //        lastVersionNames.Add(name);
            //    }
            //}
            //foreach(string name in lastVersionNames)
            //{
            //    Console.WriteLine(name);
            //}


            //var names = students.Where(st=>st.Score>3)
            //                    .Select(st=>st.Name+" "+st.Surname)
            //                    .Where(st=>st.Count(c=>c=='a')==1)
            //                    .ToList();


            //Surnameleri cixmalidir hansi telebelerki yay aylarinda andan olublar ve scorlar 3den boyukdur


        }
    }
}
