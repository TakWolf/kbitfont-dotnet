namespace KbitSpec.Tests.TestUtils;

internal static class CommonData
{
    public static TheoryData<string, string> KbitsTestFontFiles => new()
    {
        { "demo", "demo.kbits" },
        { "macintosh", "Athens.kbits" },
        { "macintosh", "Geneva-12.kbits" },
        { "macintosh", "New-York-14.kbits" }
    };

    public static TheoryData<string, string> KbitxTestFontFiles => new()
    {
        { "demo", "demo.kbitx" },
        { "macintosh", "Athens.kbitx" },
        { "macintosh", "Geneva-12.kbitx" },
        { "macintosh", "New-York-14.kbitx" }
    };
}
