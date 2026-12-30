using System.Collections.Generic;
using ProtoBuf;
using ProtoBuf.Meta;

namespace AotFixtures.ShouldSerialize;

[ProtoContract, ProtoShouldSerialize(nameof(HasValue))]
public struct Optional<T>
{
    public Optional(T value)
    {
        HasValue = true;
        Value = value;
    }

    [ProtoMember(1)] public bool HasValue { get; set; }
    [ProtoMember(2)] public T Value { get; set; }
}

[ProtoContract, ProtoShouldSerialize(nameof(HasContent))]
public class Note
{
    [ProtoMember(1)] public string Text { get; set; }

    public bool HasContent() => !string.IsNullOrEmpty(Text);
}

[ProtoContract]
public class ShouldSerialize
{
    [ProtoMember(1)] public Optional<int> Number { get; set; }
    [ProtoMember(2)] public Optional<string> Text;
    [ProtoMember(3)] public Optional<int>? Nullable { get; set; }
    [ProtoMember(4)] public Note Note { get; set; }

    // the naming convention wins over the type
    [ProtoMember(5)] public Optional<int> Convention { get; set; }
    public bool ShouldSerializeConvention() => true;

    [ProtoMember(6, IsRequired = true)] public Optional<int> Required { get; set; }

    // elements are always written, since leaving one out would change the list
    [ProtoMember(7)] public List<Optional<int>> Many { get; set; } = new List<Optional<int>>();
}

[ProtoModel]
[ProtoSerializable(typeof(ShouldSerialize))]
public partial class ShouldSerializeModel : TypeModel
{
}

public static class ShouldSerializeSamples
{
    public static object[] Values =>
    [
        new ShouldSerialize(),
        new ShouldSerialize { Number = new Optional<int>(0), Text = new Optional<string>(null), Nullable = new Optional<int>(1) },
        new ShouldSerialize { Number = new Optional<int>(7), Text = new Optional<string>("a"), Note = new Note { Text = "b" } },
        new ShouldSerialize { Convention = new Optional<int>(4), Required = new Optional<int>(2) },
        new ShouldSerialize { Many = { new Optional<int>(), new Optional<int>(3) } },
    ];
}
