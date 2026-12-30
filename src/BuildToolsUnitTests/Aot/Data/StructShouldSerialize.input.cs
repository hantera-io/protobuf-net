using System.Collections.Generic;
using ProtoBuf;
using ProtoBuf.Meta;

namespace AotFixtures.StructShouldSerialize;

[ProtoContract]
public struct Optional<T>
{
    public Optional(T value)
    {
        HasValue = true;
        Value = value;
    }

    [ProtoMember(1)] public bool HasValue { get; set; }
    [ProtoMember(2)] public T Value { get; set; }

    public bool ShouldSerialize() => HasValue;
}

[ProtoContract]
public class StructShouldSerialize
{
    [ProtoMember(1)] public Optional<int> Number { get; set; }
    [ProtoMember(2)] public Optional<string> Text;

    // the declaring type wins
    [ProtoMember(3)] public Optional<int> Named { get; set; }
    public bool ShouldSerializeNamed() => true;

    [ProtoMember(4, IsRequired = true)] public Optional<int> Required { get; set; }

    // elements are always written, since leaving one out would change the list
    [ProtoMember(5)] public List<Optional<int>> Many { get; set; } = new List<Optional<int>>();
}

[ProtoModel]
[ProtoSerializable(typeof(StructShouldSerialize))]
public partial class StructShouldSerializeModel : TypeModel
{
}

public static class StructShouldSerializeSamples
{
    public static object[] Values =>
    [
        new StructShouldSerialize(),
        new StructShouldSerialize { Number = new Optional<int>(0), Text = new Optional<string>(null) },
        new StructShouldSerialize { Number = new Optional<int>(7), Text = new Optional<string>("a") },
        new StructShouldSerialize { Named = new Optional<int>(1), Required = new Optional<int>(2) },
        new StructShouldSerialize { Many = { new Optional<int>(), new Optional<int>(3) } },
    ];
}
