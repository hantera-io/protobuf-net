using ProtoBuf.Meta;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace ProtoBuf.Test.Serializers
{
    public class ProtoShouldSerializeTests
    {
        [ProtoContract, ProtoShouldSerialize(nameof(HasValue))]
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
        }

        [ProtoContract, ProtoShouldSerialize(nameof(HasContent))]
        public class Note
        {
            [ProtoMember(1)]
            public string Text { get; set; }

            public virtual bool HasContent() => !string.IsNullOrEmpty(Text);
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

            [ProtoMember(4)]
            public Optional<int>? Nullable { get; set; }

            [ProtoMember(5)]
            public Note Note { get; set; }

            [ProtoMember(6)]
            public List<Optional<int>> Many { get; set; }
        }

        [ProtoContract]
        public class MemberContract
        {
            [ProtoMember(1), ProtoShouldSerialize(nameof(WriteNumber))]
            public Optional<int> Number { get; set; }

            // the attribute wins over the naming convention
            [ProtoMember(2), ProtoShouldSerialize(nameof(WriteCount))]
            public int Count { get; set; }

            public bool ShouldSerializeCount() => false;

            public bool WriteNumber { get; set; }

            public bool WriteCount() => Count >= 0;
        }

        [ProtoContract]
        public class ConventionContract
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

            public bool ShouldSerialize() => false;
        }

        [ProtoContract]
        public class PlainContract
        {
            [ProtoMember(1)]
            public Plain Value { get; set; }
        }

        [ProtoContract, ProtoShouldSerialize("Missing")]
        public struct Invalid
        {
            [ProtoMember(1)]
            public int Value { get; set; }
        }

        [ProtoContract]
        public class InvalidTypeContract
        {
            [ProtoMember(1)]
            public Invalid Value { get; set; }
        }

        [ProtoContract]
        public class InvalidMemberContract
        {
            [ProtoMember(1), ProtoShouldSerialize(nameof(Value))]
            public int Value { get; set; }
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
            => ForEachModel(typeof(Contract), model =>
            {
                Assert.Equal("", Write(model, new Contract()));
                Assert.Equal("", Write(model, new Contract { Nullable = new Optional<int>(), Note = new Note() }));
            });

        [Fact]
        public void SetValuesAreWritten()
            => ForEachModel(typeof(Contract), model =>
            {
                Assert.Equal("0A-02-08-01-12-02-08-01-22-04-08-01-10-07-2A-03-0A-01-61", Write(model, new Contract
                {
                    Number = new Optional<int>(0),
                    Text = new Optional<string>(null),
                    Nullable = new Optional<int>(7),
                    Note = new Note { Text = "a" },
                }));

                var clone = Read<Contract>(model, 0x0A, 0x02, 0x08, 0x01, 0x12, 0x02, 0x08, 0x01);
                Assert.True(clone.Number.HasValue);
                Assert.Equal(0, clone.Number.Value);
                Assert.True(clone.Text.HasValue);
                Assert.Null(clone.Text.Value);
                Assert.False(clone.Date.HasValue);
                Assert.Null(clone.Nullable);
                Assert.Null(clone.Note);
            });

        [Fact]
        public void EmptyFieldsAreReadAsUnset()
            => ForEachModel(typeof(Contract), model => Assert.False(Read<Contract>(model, 0x0A, 0x00).Number.HasValue));

        [Fact]
        public void ElementsOfCollectionsAreAlwaysWritten()
            => ForEachModel(typeof(Contract), model => Assert.Equal("32-00", Write(model, new Contract { Many = new List<Optional<int>> { default } })));

        [Fact]
        public void MemberAttributeTakesPrecedence()
            => ForEachModel(typeof(MemberContract), model =>
            {
                Assert.Equal("10-00", Write(model, new MemberContract { Number = new Optional<int>(1) }));
                Assert.Equal("0A-00", Write(model, new MemberContract { WriteNumber = true, Count = -1 }));
            });

        [Fact]
        public void MemberConventionTakesPrecedenceOverType()
            => ForEachModel(typeof(ConventionContract), model => Assert.Equal("0A-00", Write(model, new ConventionContract())));

        [Fact]
        public void RequiredMembersAreAlwaysWritten()
            => ForEachModel(typeof(RequiredContract), model => Assert.Equal("0A-00", Write(model, new RequiredContract())));

        [Fact]
        public void TypesWithoutTheAttributeAreUnaffected()
            => ForEachModel(typeof(PlainContract), model => Assert.Equal("0A-00", Write(model, new PlainContract())));

        [Theory]
        [InlineData(typeof(InvalidTypeContract), "Missing")]
        [InlineData(typeof(InvalidMemberContract), "Value")]
        public void InvalidNamesAreReported(Type type, string memberName)
        {
            var ex = Assert.Throws<InvalidOperationException>(() =>
            {
                var model = RuntimeTypeModel.Create();
                model.Add(type, true);
                model.CompileInPlace();
            });
            Assert.StartsWith($"[ProtoShouldSerialize(\"{memberName}\")]", ex.Message);
        }
    }
}
