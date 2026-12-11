using System;
using System.Collections.Generic;

public class TreeNode
{
    public string Name { get; }
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public static class TreeBuilder
{
    public static TreeNode Build(string[] lines)
    {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
            throw new FormatException("На первой строке должно быть имя корневого каталога.");

        TreeNode root = new TreeNode(lines[0].Trim());
        int index = 1;
        ReadChildren(lines, ref index, root, false);
        return root;
    }

    private static void ReadChildren(string[] lines, ref int index, TreeNode parent, bool needsEnd)
    {
        while (index < lines.Length)
        {
            string line = lines[index].Trim();
            index++;

            if (line.Length == 0)
                continue;

            if (line == "END")
            {
                if (!needsEnd)
                    throw new FormatException($"Лишний END в строке {index}.");
                return;
            }

            if (!line.StartsWith("BEGIN ", StringComparison.Ordinal))
                throw new FormatException($"Ожидалось BEGIN с именем каталога или END в строке {index}.");

            TreeNode child = new TreeNode(line.Substring(6).Trim());
            parent.Children.Add(child);
            ReadChildren(lines, ref index, child, true);
        }

        if (needsEnd)
            throw new FormatException($"Для каталога «{parent.Name}» отсутствует END.");
    }

    public static List<string> GetTreeLines(TreeNode root)
    {
        List<string> result = new List<string>();
        result.Add($"{root.Name} ({root.Children.Count})");
        AddChildLines(root, "", result);
        return result;
    }

    private static void AddChildLines(TreeNode parent, string prefix, List<string> result)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            TreeNode child = parent.Children[i];
            string branch = "├─";
            string childPrefix = prefix + "│ ";
            if (i == parent.Children.Count - 1)
            {
                branch = "└─";
                childPrefix = prefix + "  ";
            }

            result.Add($"{prefix}{branch}{child.Name} ({child.Children.Count})");
            AddChildLines(child, childPrefix, result);
        }
    }
}
