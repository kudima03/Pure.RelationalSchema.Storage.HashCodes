using System.Collections;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.HashCodes.Tests.Fakes;

using String = Pure.Primitives.String.String;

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
    public void DeterminedWithCompositeIndex()
    {
        IColumn first = new Column.Column(new String("First"), new StringColumnType());
        IColumn second = new Column.Column(new String("Second"), new IntColumnType());
        Assert.Equal(
            "7D70A462D2895CBF7E76544875D3AE4F450724F7581ACC3E6953474C295C1303",
            Convert.ToHexString(
                [
                    .. new StoredTableDataSetHash(
                        new FakeTableDataset(
                            new Table.Table(
                                new String("Table"),
                                [first, second],
                                [new Index.Index(new True(), [first, second])]
                            )
                        )
                    ),
                ]
            )
        );
    }

    [Fact]
    public void IndexColumnOrderMatters()
    {
        IColumn first = new Column.Column(new String("First"), new StringColumnType());
        IColumn second = new Column.Column(new String("Second"), new IntColumnType());
        Assert.False(
            new StoredTableDataSetHash(
                new FakeTableDataset(
                    new Table.Table(
                        new String("Table"),
                        [first, second],
                        [new Index.Index(new True(), [first, second])]
                    )
                )
            ).SequenceEqual(
                new StoredTableDataSetHash(
                    new FakeTableDataset(
                        new Table.Table(
                            new String("Table"),
                            [first, second],
                            [new Index.Index(new True(), [second, first])]
                        )
                    )
                )
            )
        );
    }

    [Fact]
    public void ColumnOrderNotMatters()
    {
        IColumn first = new Column.Column(new String("First"), new StringColumnType());
        IColumn second = new Column.Column(new String("Second"), new IntColumnType());
        IIndex index = new Index.Index(new True(), [first, second]);
        Assert.True(
            new StoredTableDataSetHash(
                new FakeTableDataset(
                    new Table.Table(new String("Table"), [first, second], [index])
                )
            ).SequenceEqual(
                new StoredTableDataSetHash(
                    new FakeTableDataset(
                        new Table.Table(new String("Table"), [second, first], [index])
                    )
                )
            )
        );
    }

    [Fact]
    public void IndexOrderNotMatters()
    {
        IColumn first = new Column.Column(new String("First"), new StringColumnType());
        IColumn second = new Column.Column(new String("Second"), new IntColumnType());
        IIndex composite = new Index.Index(new True(), [first, second]);
        IIndex single = new Index.Index(new False(), [second]);
        Assert.True(
            new StoredTableDataSetHash(
                new FakeTableDataset(
                    new Table.Table(
                        new String("Table"),
                        [first, second],
                        [composite, single]
                    )
                )
            ).SequenceEqual(
                new StoredTableDataSetHash(
                    new FakeTableDataset(
                        new Table.Table(
                            new String("Table"),
                            [first, second],
                            [single, composite]
                        )
                    )
                )
            )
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
            new StoredTableDataSetHash(dataset).Equals(
                new StoredTableDataSetHash(dataset)
            )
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
