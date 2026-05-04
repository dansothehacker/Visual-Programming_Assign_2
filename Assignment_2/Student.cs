using System;

namespace Assignment_2
{
    // iii. Custom exception for negative marks
    public class NegativeMarkException : Exception
    {
        public NegativeMarkException(string message) : base(message) { }
    }

    // i. Create a class Student
    public class Student
    {
        // Private fields
        private string name;
        private double test1;
        private double test2;

        // Properties
        public string Name { get => name; set => name = value; }

        public Student(string name, double t1, double t2)
        {
            // Validation: Throw custom exception if marks are negative
            if (t1 < 0 || t2 < 0)
                throw new NegativeMarkException("Marks cannot be negative! Please check your input.");

            this.name = name;
            this.test1 = t1;
            this.test2 = t2;
        }

        // Methods
        public double CalculateAverage()
        {
            return (test1 + test2) / 2;
        }

        public bool HasPassed()
        {
            return CalculateAverage() >= 50; // Pass mark set at 50
        }
    }
}