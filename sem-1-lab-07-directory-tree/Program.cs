using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = Path.Combine(AppContext.BaseDirectory, "tree.txt");

        try
        {
            string[] lines = File.ReadAllLines(path);
            TreeNode root = TreeBuilder.Build(lines);
            foreach (string row in TreeBuilder.GetTreeLines(root))
            {
                Console.WriteLine(row);
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось построить дерево. {exception.Message}");
        }
    }
}
