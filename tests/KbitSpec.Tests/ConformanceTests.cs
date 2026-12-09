using KbitSpec.Tests.TestUtils;

namespace KbitSpec.Tests;

public class ConformanceTests
{
    [Theory]
    [MemberData(nameof(CommonData.KbitsTestFontFiles), MemberType = typeof(CommonData))]
    public void TestLoadSaveKbits(string fontDir, string fontFileName)
    {
        var loadPath = Path.Combine("assets", fontDir, fontFileName);
        var savePath = Path.Combine(PathUtil.CreateTempDir(), fontFileName);
        var font = KbitFont.LoadKbits(loadPath);
        font.SaveKbits(savePath);
        Assert.Equal(File.ReadAllBytes(loadPath), File.ReadAllBytes(savePath));
    }

    [Theory]
    [MemberData(nameof(CommonData.KbitxTestFontFiles), MemberType = typeof(CommonData))]
    public void TestLoadSaveKbitx(string fontDir, string fontFileName)
    {
        var loadPath = Path.Combine("assets", fontDir, fontFileName);
        var savePath = Path.Combine(PathUtil.CreateTempDir(), fontFileName);
        var font = KbitFont.LoadKbitx(loadPath);
        font.SaveKbitx(savePath);
        Assert.Equal(File.ReadAllText(loadPath).ReplaceLineEndings("\n"), File.ReadAllText(savePath));
    }

    [Theory]
    [MemberData(nameof(CommonData.KbitsTestFontFiles), MemberType = typeof(CommonData))]
    public void TestParseDumpKbits(string fontDir, string fontFileName)
    {
        var data = File.ReadAllBytes(Path.Combine("assets", fontDir, fontFileName));
        var font = KbitFont.ParseKbits(data);
        Assert.Equal(data, font.DumpKbitsToBytes());
    }

    [Theory]
    [MemberData(nameof(CommonData.KbitxTestFontFiles), MemberType = typeof(CommonData))]
    public void TestParseDumpKbitx(string fontDir, string fontFileName)
    {
        var data = File.ReadAllText(Path.Combine("assets", fontDir, fontFileName));
        var font = KbitFont.ParseKbitx(data);
        Assert.Equal(data.ReplaceLineEndings("\n"), font.DumpKbitxToString());
    }
}
