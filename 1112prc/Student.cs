namespace Homework
{
    internal class Student
    {
        private string _firstName;
        private string _lastName;
        private int _age;
        private string _university;

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public int Age
        {
            get { return _age; }
            set { _age = value; }
        }

        public string University
        {
            get { return _university; }
            set { _university = value; }
        }

        public Student(string firstName, string lastName, int age, string university)
        {
            _firstName = firstName;
            _lastName = lastName;
            _age = age;
            _university = university;
        }

        public override string ToString()
        {
            return $"{_firstName} {_lastName}, Age: {_age}, University: {_university}";
        }
    }
}