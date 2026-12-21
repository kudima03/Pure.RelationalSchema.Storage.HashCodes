using System.Collections;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.HashCodes.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.HashCodes.Tests;

public sealed record StoredSchemaDataSetHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "C8DA5A153B591449906BE2D658BFC0B21D042E2131B99FCB76F7A46BD9BC166F",
            Convert.ToHexString([.. new StoredSchemaDataSetHash(new FakeSchemaDataset())])
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new StoredSchemaDataSetHash(new FakeSchemaDataset());

        int count = 0;

        foreach (object _ in hash)
        {
            count++;
        }

        Assert.Equal(32, count);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IStoredSchemaDataSet dataset = new FakeSchemaDataset();
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredSchemaDataSetHash(dataset).Equals(new StoredSchemaDataSetHash(dataset))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredSchemaDataSetHash(new FakeSchemaDataset()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredSchemaDataSetHash(new FakeSchemaDataset()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredSchemaDataSetHash(new FakeSchemaDataset()).ToString()
        );
    }
}
