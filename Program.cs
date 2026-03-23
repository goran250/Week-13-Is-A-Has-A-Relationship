namespace Is_A_Has_A_Relationship
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Student student1 = new Student(1, "Jenny", "Svensson", "Storgatan 20", "25715", "Malmö");
            Student student2 = new Student(2, "John", "Larsson", "Storgatan 21", "25715", "Malmö");
            Teacher teacher = new Teacher(3, "Göran", "Rosenberg", "Västergatan 44A", "273 34", "Tomelilla");

            List<Person> persons = new List<Person>();
            persons.Add(student1);
            persons.Add(student2);
            persons.Add(teacher);

            foreach (Person person in persons)
            {
                Console.WriteLine(person.Print());
            }
        }
    }

    // Base Class
    class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Address Address { get; set; }

        public Person()
        {
        }
        public Person(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }

        // Constructor with Address information
        public Person(int id, string firstName, string lastName, string street, string postalCode, string city)
        {
            this.Id = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = new Address(street, postalCode, city);
        }

        public string Print()
        {
            return "\n" + Id + "\n" + FirstName + " " + LastName + "\n" + Address.Street + "\n" + Address.PostalCode + " " + Address.City;
        }
    }

    // Derived Classes
    class Student : Person
    {
        public Student(int id, string firstName, string lastName, string street, string zipCode, string city) : base(id, firstName, lastName, street,zipCode, city)
        {
        }
    }

    class Teacher : Person
    {
        public Teacher(int id, string firstName, string lastName, string street, string zipCode, string city)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Address = new Address(street, zipCode, city);
        }
    }

    class Address
    {
        public Address(string street, string postalCode, string city)
        {
            Street = street;
            PostalCode = postalCode;
            City = city;
        }

        public string Street { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
    }
}





























