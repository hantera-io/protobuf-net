using System;

namespace ProtoBuf
{
    /// <summary>
    /// Names a public <c>bool</c> property or parameterless method of the type, which decides whether
    /// a value of the type is written when a single member holds it.
    /// </summary>
    /// <remarks>This only affects writing: a value that is not written is simply missing when reading.
    /// To decide for one member instead, use <c>ShouldSerialize{Name}()</c> or <c>{Name}Specified</c> on the
    /// type that declares it; that takes precedence.</remarks>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
    public sealed class ProtoShouldSerializeAttribute : Attribute
    {
        /// <summary>Creates a new instance</summary>
        /// <param name="memberName">The name of the property or method to use</param>
        public ProtoShouldSerializeAttribute(string memberName) => MemberName = memberName;

        /// <summary>The name of the property or method to use</summary>
        public string MemberName { get; }
    }
}
