using System;

namespace ProtoBuf
{
    /// <summary>
    /// Names a public <c>bool</c> property or parameterless method that decides whether something is written.
    /// On a type, it is a member of that type, and applies wherever a value of the type is held by a single
    /// member; on a field or property, it is a member of the declaring type, and takes precedence.
    /// </summary>
    /// <remarks>This only affects writing: a value that is not written is simply missing when reading.</remarks>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property,
        AllowMultiple = false, Inherited = true)]
    public sealed class ProtoShouldSerializeAttribute : Attribute
    {
        /// <summary>Creates a new instance</summary>
        /// <param name="memberName">The name of the property or method to use</param>
        public ProtoShouldSerializeAttribute(string memberName) => MemberName = memberName;

        /// <summary>The name of the property or method to use</summary>
        public string MemberName { get; }
    }
}
