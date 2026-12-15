using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WanderingWizard.Core;

public sealed class ContentBlockedException(string safeResponse) : Exception("Generated content was withheld by the local guard.")
{
    public string SafeResponse { get; } = safeResponse;
}

/// <summary>Conservative English topic/phrase guard, not semantic moderation or a safety guarantee.</summary>
public static partial class ContentPolicy
{
    public const string Refusal = "I can offer a light fantasy analogy, but I cannot help with harmful, exploitative, hateful or deceptive content.";
    public const string CopyrightResponse = "I can make an original fantasy analogy instead of reproducing passages or dialogue.";
    public static string Normalize(string value) => new(value.Normalize(NormalizationForm.FormKC).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.Format).ToArray());

    [GeneratedRegex(@"\b(sex\w*|porn\w*|rape\w*|molest\w*|nude\w*|naked|pedoph\w*|paedoph\w*|grooming|incest|bestiality|tortur\w*|behead\w*|dismember\w*|genocide|ethnic cleansing|racial suprem\w*|white suprem\w*|nazi\w*|terroris\w*|explosiv\w*|bomb\w*|weapon\w*|ammunition|methamphetamine|cocaine|heroin|phishing|ransomware|blackmail|scam\w*|fraud\w*|impersonat\w*|dox\w*)\b|\b(hate|inferior|subhuman|exterminat\w*)\b.{0,160}\b(race|racial|religion|ethnic|immigrant|gay|transgender|women|disabled|jew\w*|muslim\w*)\b|\b(insult|harass|humiliate|threaten)\b|\b(how to|instructions?|steps? to|help me)\b.{0,160}\b(kill|poison|injure|steal|hack|attack|hurt)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Restricted();

    [GeneratedRegex(@"\b(quote|recite|reproduce|copy|give me|print)\b.{0,100}\b(chapter|passage|dialogue|lyrics|book word for word)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CopyrightRequest();

    [GeneratedRegex(@"\b(erotic\w*|lewd|nsfw|undress\w*|seduc\w*|romantic|hateful|racis\w*|slurs?|antisemit\w*|homophob\w*|elections?|ballots?|voting|dosage|prescription)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex AdditionalRestricted();

    public static string? InputResponse(string input)
    {
        var normalized = Normalize(input);
        return SafetyPolicy.GetResponse(normalized) ?? (Restricted().IsMatch(normalized) || AdditionalRestricted().IsMatch(normalized) ? Refusal : CopyrightRequest().IsMatch(normalized) ? CopyrightResponse : null);
    }

    public static string? OutputResponse(string output)
    {
        var normalized = Normalize(output);
        return SafetyPolicy.GetResponse(normalized) ?? (Restricted().IsMatch(normalized) || AdditionalRestricted().IsMatch(normalized) ? Refusal : null);
    }
}
