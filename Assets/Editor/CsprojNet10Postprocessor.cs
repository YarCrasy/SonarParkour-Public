using System.Text.RegularExpressions;
using UnityEditor;

public sealed class CsprojNet10Postprocessor : AssetPostprocessor
{
    private const string DesiredTargetFramework = "net10.0";
    private const string DesiredLangVersion = "latest";

    private static readonly Regex TargetFrameworkRegex =
        new(@"<TargetFramework>.*?</TargetFramework>", RegexOptions.Singleline);

    private static readonly Regex LangVersionRegex =
        new(@"<LangVersion>.*?</LangVersion>", RegexOptions.Singleline);

    public static string OnGeneratedCSProject(string path, string content)
    {
        var updated = ReplaceOrInsert(content, TargetFrameworkRegex, "TargetFramework", DesiredTargetFramework);
        updated = ReplaceOrInsert(updated, LangVersionRegex, "LangVersion", DesiredLangVersion);
        return updated;
    }

    private static string ReplaceOrInsert(string content, Regex tagRegex, string tagName, string value)
    {
        var replacement = $"<{tagName}>{value}</{tagName}>";
        if (tagRegex.IsMatch(content))
        {
            return tagRegex.Replace(content, replacement, 1);
        }

        const string propertyGroupClose = "</PropertyGroup>";
        var propertyGroupCloseIndex = content.IndexOf(propertyGroupClose);
        if (propertyGroupCloseIndex < 0)
        {
            return content;
        }

        return content.Insert(propertyGroupCloseIndex, $"    {replacement}\n");
    }
}
