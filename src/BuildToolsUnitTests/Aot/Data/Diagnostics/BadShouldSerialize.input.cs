using ProtoBuf;
using ProtoBuf.Meta;

namespace AotFixtures.BadShouldSerialize;

[ProtoContract, ProtoShouldSerialize("Missing")]
public struct Missing
{
    [ProtoMember(1)] public int Value { get; set; }
}

[ProtoContract, ProtoShouldSerialize(nameof(Value))]
public struct NotBool
{
    [ProtoMember(1)] public int Value { get; set; }
}

[ProtoContract]
public class HoldsMissing
{
    [ProtoMember(1)] public Missing Value { get; set; }
}

[ProtoContract]
public class HoldsNotBool
{
    [ProtoMember(1)] public NotBool Value { get; set; }
}

[ProtoModel]
[ProtoSerializable(typeof(HoldsMissing))]
[ProtoSerializable(typeof(HoldsNotBool))]
public partial class BadShouldSerializeModel : TypeModel
{
}
