namespace KbitSpec.Tests;

public class KbitGlyphKeyTests
{
    [Fact]
    public void TestIntegerValueAccess()
    {
        var value = new KbitGlyphKey(42);
        Assert.True(value.IsInt);
        Assert.False(value.IsString);
        Assert.Equal(42, value.AsInt());
        Assert.Throws<InvalidOperationException>(value.AsString);
    }

    [Fact]
    public void TestStringValueAccess()
    {
        var value = new KbitGlyphKey("hello");
        Assert.True(value.IsString);
        Assert.False(value.IsInt);
        Assert.Equal("hello", value.AsString());
        Assert.Throws<InvalidOperationException>(() => value.AsInt());
    }

    [Fact]
    public void TestRejectNullStringValue()
    {
        Assert.Throws<ArgumentNullException>(() => new KbitGlyphKey(null!));
    }

    [Fact]
    public void TestDefaultValueIsIntegerZero()
    {
        KbitGlyphKey value = default;
        Assert.True(value.IsInt);
        Assert.Equal(0, value.AsInt());
    }

    [Fact]
    public void TestDeconstructIntegerValue()
    {
        var value = new KbitGlyphKey(42);
        var (intValue, stringValue) = value;
        Assert.Equal(42, intValue);
        Assert.Null(stringValue);
    }

    [Fact]
    public void TestDeconstructStringValue()
    {
        var value = new KbitGlyphKey("hello");
        var (intValue, stringValue) = value;
        Assert.Equal("hello", stringValue);
        Assert.Null(intValue);
    }

    [Fact]
    public void TestImplicitConversionFromInteger()
    {
        KbitGlyphKey value = 42;
        Assert.True(value.IsInt);
        Assert.Equal(42, value.AsInt());
    }

    [Fact]
    public void TestImplicitConversionFromString()
    {
        KbitGlyphKey value = "hello";
        Assert.True(value.IsString);
        Assert.Equal("hello", value.AsString());
    }

    [Fact]
    public void TestExplicitConversionToInteger()
    {
        var value = (int)new KbitGlyphKey(42);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TestExplicitConversionToString()
    {
        var value = (string)new KbitGlyphKey("hello");
        Assert.Equal("hello", value);
    }

    [Fact]
    public void TestExplicitConversionRejectsWrongValueType()
    {
        Assert.Throws<InvalidOperationException>(() => (string)new KbitGlyphKey(42));
        Assert.Throws<InvalidOperationException>(() => (int)new KbitGlyphKey("hello"));
    }

    [Theory]
    [InlineData(1, 2, -1)]
    [InlineData(2, 1, 1)]
    [InlineData(1, 1, 0)]
    [InlineData("a", "b", -1)]
    [InlineData("b", "a", 1)]
    [InlineData("a", "a", 0)]
    [InlineData(1, "a", -1)]
    [InlineData("a", 1, 1)]
    public void TestCompareTo(KbitGlyphKey left, KbitGlyphKey right, int expected)
    {
        Assert.Equal(expected, left.CompareTo(right));
    }

    [Fact]
    public void TestEqualIntegersCompareEqual()
    {
        var a = new KbitGlyphKey(42);
        var b = new KbitGlyphKey(42);
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void TestDifferentIntegersCompareUnequal()
    {
        var a = new KbitGlyphKey(1);
        var b = new KbitGlyphKey(42);
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestEqualStringsCompareEqual()
    {
        var a = new KbitGlyphKey("hello");
        var b = new KbitGlyphKey("hello");
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void TestDifferentStringsCompareUnequal()
    {
        var a = new KbitGlyphKey("hello");
        var b = new KbitGlyphKey("world");
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestIntegerComparesUnequalToString()
    {
        var a = new KbitGlyphKey(42);
        var b = new KbitGlyphKey("hello");
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestStringComparesUnequalToInteger()
    {
        var a = new KbitGlyphKey("hello");
        var b = new KbitGlyphKey(42);
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestEqualIntegersHaveEqualHashCodes()
    {
        var a = new KbitGlyphKey(42);
        var b = new KbitGlyphKey(42);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestEqualStringsHaveEqualHashCodes()
    {
        var a = new KbitGlyphKey("hello");
        var b = new KbitGlyphKey("hello");
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestIntegerAndStringHashCodesDiffer()
    {
        var a = new KbitGlyphKey(42);
        var b = new KbitGlyphKey("hello");
        Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestIntegerStringRepresentation()
    {
        var value = new KbitGlyphKey(42);
        Assert.Equal("42", value.ToString());
    }

    [Fact]
    public void TestStringValueRepresentation()
    {
        var value = new KbitGlyphKey("hello");
        Assert.Equal("hello", value.ToString());
    }
}
