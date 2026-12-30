using ProtoBuf.Meta;
using System;
using System.IO;
using Xunit;

namespace ProtoBuf.Test.Serializers
{
    public class StructShouldSerializeTests
    {
        [ProtoContract]
        public struct Optional<T>
        {
            public Optional(T value)
            {
                HasValue = true;
                Value = value;
            }

            [ProtoMember(1)]
            public bool HasValue { get; set; }

            [ProtoMember(2)]
            public T Value { get; set; }

            public bool ShouldSerialize() => HasValue;
        }

        [ProtoContract]
        public class Contract
        {
            [ProtoMember(1)]
            public Optional<int> Number { get; set; }

            [ProtoMember(2)]
            public Optional<string> Text;

            [ProtoMember(3)]
            public Optional<DateTime> Date { get; set; }
        }

        [ProtoContract]
        public class MemberConventionContract
        {
            [ProtoMember(1)]
            public Optional<int> Number { get; set; }

            public bool ShouldSerializeNumber() => true;
        }

        [ProtoContract]
        public class RequiredContract
        {
            [ProtoMember(1, IsRequired = true)]
            public Optional<int> Number { get; set; }
        }

        [ProtoContract]
        public struct Plain
        {
            [ProtoMember(1)]
            public int Value { get; set; }
        }

        [ProtoContract]
        public class PlainContract
        {
            [ProtoMember(1)]
            public Plain Value { get; set; }
        }

        private static void ForEachModel(Type type, Action<TypeModel> test)
        {
            var model = RuntimeTypeModel.Create();
            model.AutoCompile = false;
            model.Add(type, true);
            test(model);

            model.CompileInPlace();
            test(model);

            test(model.Compile());
        }

        private static string Write(TypeModel model, object value)
        {
            using var ms = new MemoryStream();
            model.Serialize(ms, value);
            return BitConverter.ToString(ms.ToArray());
        }

        private static T Read<T>(TypeModel model, params byte[] payload)
        {
            using var ms = new MemoryStream(payload);
            return (T)model.Deserialize(ms, null, typeof(T));
        }

        [Fact]
        public void UnsetValuesAreNotWritten()
            => ForEachModel(typeof(Contract), model => Assert.Equal("", Write(model, new Contract())));

        [Fact]
        public void SetValuesAreWritten()
            => ForEachModel(typeof(Contract), model =>
            {
                var value = new Contract { Number = new Optional<int>(0), Text = new Optional<string>(null) };
                Assert.Equal("0A-02-08-01-12-02-08-01", Write(model, value));

                var clone = Read<Contract>(model, 0x0A, 0x02, 0x08, 0x01, 0x12, 0x02, 0x08, 0x01);
                Assert.True(clone.Number.HasValue);
                Assert.Equal(0, clone.Number.Value);
                Assert.True(clone.Text.HasValue);
                Assert.Null(clone.Text.Value);
                Assert.False(clone.Date.HasValue);
            });

        [Fact]
        public void EmptyFieldsAreReadAsUnset()
            => ForEachModel(typeof(Contract), model => Assert.False(Read<Contract>(model, 0x0A, 0x00).Number.HasValue));

        [Fact]
        public void MemberConventionTakesPrecedence()
            => ForEachModel(typeof(MemberConventionContract), model => Assert.Equal("0A-00", Write(model, new MemberConventionContract())));

        [Fact]
        public void RequiredMembersAreAlwaysWritten()
            => ForEachModel(typeof(RequiredContract), model => Assert.Equal("0A-00", Write(model, new RequiredContract())));

        [Fact]
        public void OtherStructsAreStillWritten()
            => ForEachModel(typeof(PlainContract), model => Assert.Equal("0A-00", Write(model, new PlainContract())));
    }
}
