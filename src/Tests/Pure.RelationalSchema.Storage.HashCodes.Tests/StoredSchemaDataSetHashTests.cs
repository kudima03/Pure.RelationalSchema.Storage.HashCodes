using System.Collections;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.HashCodes.Tests.Fakes;
using String = Pure.Primitives.String.String;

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
    public void DeterminedWithCompositeForeignKey()
    {
        IColumn parentFirst = new Column.Column(new String("Id1"), new IntColumnType());
        IColumn parentSecond = new Column.Column(new String("Id2"), new IntColumnType());
        IColumn childFirst = new Column.Column(new String("Ref1"), new IntColumnType());
        IColumn childSecond = new Column.Column(new String("Ref2"), new IntColumnType());
        ITable parent = new Table.Table(
            new String("Parent"),
            [parentFirst, parentSecond],
            []
        );
        ITable child = new Table.Table(
            new String("Child"),
            [childFirst, childSecond],
            []
        );
        Assert.Equal(
            "349B4723D08C4B5E7F7DCB357B5CEB6C266DF71281376334E4B0359529B78E67",
            Convert.ToHexString(
                [
                    .. new StoredSchemaDataSetHash(
                        new FakeSchemaDataset(
                            new Schema.Schema(
                                new String("Schema"),
                                [parent, child],
                                [
                                    new ForeignKey.ForeignKey(
                                        child,
                                        [childFirst, childSecond],
                                        parent,
                                        [parentFirst, parentSecond]
                                    ),
                                ]
                            )
                        )
                    ),
                ]
            )
        );
    }

    [Fact]
    public void ForeignKeyColumnOrderMatters()
    {
        IColumn parentFirst = new Column.Column(new String("Id1"), new IntColumnType());
        IColumn parentSecond = new Column.Column(new String("Id2"), new IntColumnType());
        IColumn childFirst = new Column.Column(new String("Ref1"), new IntColumnType());
        IColumn childSecond = new Column.Column(new String("Ref2"), new IntColumnType());
        ITable parent = new Table.Table(
            new String("Parent"),
            [parentFirst, parentSecond],
            []
        );
        ITable child = new Table.Table(
            new String("Child"),
            [childFirst, childSecond],
            []
        );
        Assert.False(
            new StoredSchemaDataSetHash(
                new FakeSchemaDataset(
                    new Schema.Schema(
                        new String("Schema"),
                        [parent, child],
                        [
                            new ForeignKey.ForeignKey(
                                child,
                                [childFirst, childSecond],
                                parent,
                                [parentFirst, parentSecond]
                            ),
                        ]
                    )
                )
            ).SequenceEqual(
                new StoredSchemaDataSetHash(
                    new FakeSchemaDataset(
                        new Schema.Schema(
                            new String("Schema"),
                            [parent, child],
                            [
                                new ForeignKey.ForeignKey(
                                    child,
                                    [childSecond, childFirst],
                                    parent,
                                    [parentSecond, parentFirst]
                                ),
                            ]
                        )
                    )
                )
            )
        );
    }

    [Fact]
    public void ForeignKeyColumnPairingMatters()
    {
        IColumn parentFirst = new Column.Column(new String("Id1"), new IntColumnType());
        IColumn parentSecond = new Column.Column(new String("Id2"), new IntColumnType());
        IColumn childFirst = new Column.Column(new String("Ref1"), new IntColumnType());
        IColumn childSecond = new Column.Column(new String("Ref2"), new IntColumnType());
        ITable parent = new Table.Table(
            new String("Parent"),
            [parentFirst, parentSecond],
            []
        );
        ITable child = new Table.Table(
            new String("Child"),
            [childFirst, childSecond],
            []
        );
        Assert.False(
            new StoredSchemaDataSetHash(
                new FakeSchemaDataset(
                    new Schema.Schema(
                        new String("Schema"),
                        [parent, child],
                        [
                            new ForeignKey.ForeignKey(
                                child,
                                [childFirst, childSecond],
                                parent,
                                [parentFirst, parentSecond]
                            ),
                        ]
                    )
                )
            ).SequenceEqual(
                new StoredSchemaDataSetHash(
                    new FakeSchemaDataset(
                        new Schema.Schema(
                            new String("Schema"),
                            [parent, child],
                            [
                                new ForeignKey.ForeignKey(
                                    child,
                                    [childFirst, childSecond],
                                    parent,
                                    [parentSecond, parentFirst]
                                ),
                            ]
                        )
                    )
                )
            )
        );
    }

    [Fact]
    public void TableOrderNotMatters()
    {
        IColumn parentFirst = new Column.Column(new String("Id1"), new IntColumnType());
        IColumn parentSecond = new Column.Column(new String("Id2"), new IntColumnType());
        IColumn childFirst = new Column.Column(new String("Ref1"), new IntColumnType());
        IColumn childSecond = new Column.Column(new String("Ref2"), new IntColumnType());
        ITable parent = new Table.Table(
            new String("Parent"),
            [parentFirst, parentSecond],
            []
        );
        ITable child = new Table.Table(
            new String("Child"),
            [childFirst, childSecond],
            []
        );
        IForeignKey foreignKey = new ForeignKey.ForeignKey(
            child,
            [childFirst, childSecond],
            parent,
            [parentFirst, parentSecond]
        );
        Assert.True(
            new StoredSchemaDataSetHash(
                new FakeSchemaDataset(
                    new Schema.Schema(new String("Schema"), [parent, child], [foreignKey])
                )
            ).SequenceEqual(
                new StoredSchemaDataSetHash(
                    new FakeSchemaDataset(
                        new Schema.Schema(
                            new String("Schema"),
                            [child, parent],
                            [foreignKey]
                        )
                    )
                )
            )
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
            new StoredSchemaDataSetHash(dataset).Equals(
                new StoredSchemaDataSetHash(dataset)
            )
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
