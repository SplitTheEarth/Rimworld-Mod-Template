using Verse;

namespace ModdingTemplate;

public class ModdingTemplate : Mod
{
    public const string ModId = "Author.ModID";
    public ModdingTemplate(ModContentPack content) : base(content)
    {
        // DONT FORGET TO EDIT YOUR RIMWORLD PATH IN "ModdingTemplate.csproj.user"
        Log.Message($"[{ModId}] Loaded");
    }
}
