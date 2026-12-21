using System.Collections;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.HashCodes.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.HashCodes.Tests;

public sealed record StoredTableDataSetHashTests
{
    [Fact]
    public void RowOrderNotMatters()
    {
        FakeTableDataset fakeDataset = new FakeTableDataset();
        IQueryable<IRow> rows = fakeDataset;
        Assert.Equal(
            "3C4C30CC1ABF42D3FAEA15FF075CC12E49D09986CA8CF7731F6F886E2AEDD733",
            Convert.ToHexString(
                [
                    .. new StoredTableDataSetHash(
                        new FakeTableDataset(fakeDataset.TableSchema, rows.Reverse())
                    ),
                ]
            )
        );
    }

    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "3C4C30CC1ABF42D3FAEA15FF075CC12E49D09986CA8CF7731F6F886E2AEDD733",
            Convert.ToHexString([.. new StoredTableDataSetHash(new FakeTableDataset())])
        );
    }

    [Fact]
    public void DeterminedOnEmptyRows()
    {
        Assert.Equal(
            "533705716A51E7B56BF515844711A0983494BAFCEA93739CB74671F2053B0172",
            Convert.ToHexString([.. new StoredTableDataSetHash(new FakeTableDataset([]))])
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new StoredTableDataSetHash(new FakeTableDataset());

        int count = 0;

        foreach (object item in hash)
        {
            count++;
        }

        Assert.Equal(32, count);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IStoredTableDataSet dataset = new FakeTableDataset();
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredTableDataSetHash(dataset).Equals(new StoredTableDataSetHash(dataset))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredTableDataSetHash(new FakeTableDataset()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredTableDataSetHash(new FakeTableDataset()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new StoredTableDataSetHash(new FakeTableDataset()).ToString()
        );
    }
}
