using System;
using UnityEngine;

public static class TranslateScript
{
    private static string CommonTranslate(string english, string portuguese)
    {
        switch (LanguageScript.gameLanguage)
        {
            case LanguageEnum.English:
                return english;
            case LanguageEnum.Portuguese:
                return portuguese;
            default:
                return english;
        }
    }

    private static string[] CommonSpeechTranslate(string[] english, string[] portuguese)
    {
        switch (LanguageScript.gameLanguage)
        {
            case LanguageEnum.English:
                return english;
            case LanguageEnum.Portuguese:
                return portuguese;
            default:
                return english;
        }
    }

    public static string TakeACookie()
    {
        return CommonTranslate("Take a Cookie", "Pegar um Cookie");
    }

    public static string EmptyJar()
    {
        return CommonTranslate("The jar is empty", "O Pote está vázio");
    }

    public static string EatTheCookie()
    {
        return CommonTranslate("Eat the Cookie", "Comer o Cookie");
    }

    public static string Talk()
    {
        return CommonTranslate("Talk", "Conversar");
    }

    public static string OpenTheDoor()
    {
        return CommonTranslate("Open the door", "Abrir a porta");
    }

    public static string EscapeDoor()
    {
        return CommonTranslate("Escape", "Escapar");
    }

    public static string KnockOnTheDoor()
    {
        return CommonTranslate("Knock on the door", "Bater na porta");
    }

    public static string Nothing()
    {
        return CommonTranslate("...", "...");
    }

    public static string GameMadeBy()
    {
        return CommonTranslate("A Game made by:", "Jogo feito por:");
    }

    public static string MadeFor()
    {
        return CommonTranslate("Made for:", "Feito para:");
    }

    public static string Thanks()
    {
        return CommonTranslate("Thank you for Playing!", "Obrigado por jogar!");
    }

    public static string Remenber()
    {
        return CommonTranslate("And remenber, dont be Lazy and Eat a cookie!", "E lembre-se, não seja preguiçoso e como um Cookie!");
    }

    public static string[] WifeInvite()
    {
        return CommonSpeechTranslate(new[] { "Wife: Shall we go for a walk?", "You: Not today...", "..." },
                                     new[] { "Esposa: Vai caminhar comigo hoje?", "Você: Hoje não...", "..." });
    }

    public static string[] WifeFinalInvite()
    {
        return CommonSpeechTranslate(new[] { "Wife: Shall we go for a walk?", "You: ... Sure, Why not!", "..." },
                                     new[] { "Esposa: Vai caminhar comigo hoje?", "Você: ... Claro, por que não?", "..." });
    }

    public static string[] WifeDie()
    {
        return CommonSpeechTranslate(new[] { "...", "...", "What have i done? ..." },
                                     new[] { "...", "...", "Oque foi que eu fiz? ..." });
    }

    public static string[] Alone()
    {
        return CommonSpeechTranslate(new[] { "Ok, let's take a cookie" },
                                     new[] { "Ok, vamos pegar um cookie" });
    }
}
