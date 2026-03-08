
class Program
{
    static void Main()
    {
        int[] grades = { 70, 55, 90, 40, 85 };

        Console.WriteLine("Students Grades:\n");

        ShowGrades(grades);

        double avg = CalculateAverage(grades);

        Console.WriteLine("\nAverage Grade = " + avg);
    }

    static void ShowGrades(int[] grades)
    {
        for (int i = 0; i < grades.Length; i++)
        {
            string result = grades[i] >= 50 ? "Pass" : "Fail";

            Console.WriteLine("Student " + (i + 1) + " : " + grades[i] + " - " + result);
        }
    }

    static double CalculateAverage(int[] grades)
    {
        int sum = 0;

        foreach (int g in grades)
        {
            sum += g;
        }

        return (double)sum / grades.Length;
    }
}