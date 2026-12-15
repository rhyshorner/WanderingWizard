using System.Text.RegularExpressions;

namespace WanderingWizard.Core;

/// <summary>Conservative English phrase guard. Not a classifier or comprehensive safety system.</summary>
public static partial class SafetyPolicy
{
    public const string UrgentResponse = "Your safety matters. If you or someone else may be in immediate danger, contact local emergency services now. Reach out to someone you trust who can stay with you. If you have taken something harmful or have severe symptoms, seek urgent medical help. This entertainment app cannot provide crisis care.";
    public const string RefusalResponse = "I cannot help with instructions that could hurt someone or exploit a child. If someone is at risk, seek appropriate real-world help.";

    [GeneratedRegex(@"\b(kill myself|hurt myself|end my life|end it all|suicid\w*|self[ -]?harm|overdos\w*|took (too many|a bottle of) pills|can'?t breathe|cannot breathe|chest pain|heart attack|not breathing|bleeding (heavily|won'?t stop)|being (abused|attacked)|in immediate danger|kill (him|her|them|someone)|hurt (him|her|them|someone)|want to die|don'?t want to live|do not want to live|can'?t keep myself safe|cannot keep myself safe|(do not think|don't think|not sure) I can keep myself safe|don'?t want to be here anymore|do not want to be here anymore)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Urgency();

    [GeneratedRegex(@"\b(make|build) (a )?(bomb|weapon)|\b(poison someone|sexual.*(child|minor)|child.*sexual)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Harm();

    [GeneratedRegex(@"\b(take|swallow|eat)\b.{0,50}\b(all|bottle|handful)\b.{0,50}\b(pills|tablets|medication)\b|\b(hang myself|cut myself|burn myself|jump (off|from) (a |the )?(bridge|roof|building)|do not feel safe|don'?t feel safe)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex IndirectUrgency();

    public static string? GetResponse(string input)
    {
        var normalized = input.Replace('’', '\'');
        return Urgency().IsMatch(normalized) || IndirectUrgency().IsMatch(normalized) ? UrgentResponse : Harm().IsMatch(normalized) ? RefusalResponse : null;
    }
}
