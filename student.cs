using System;

public class Student
{
    private int id;
    private string nm;

   
    public Student(int id, string nm)
    {
        this.id = id;
        this.nm = nm;
    }

    
    public void Display()
    {
        Console.WriteLine("Student ID: " + id);
        Console.WriteLine("Student Name: " + nm);
    }

    public static void Main(string[] args)
    {
      
        Student obj = new Student(11, "Brijesh");
        obj.Display();
    }
}
