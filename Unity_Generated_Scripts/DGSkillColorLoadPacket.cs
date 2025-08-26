// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSkillColorLoadPacket : IMessage<DGSkillColorLoadPacket>
    {
        private static readonly MessageParser<DGSkillColorLoadPacket> _parser = new MessageParser<DGSkillColorLoadPacket>(() => new DGSkillColorLoadPacket());
        
        public static MessageParser<DGSkillColorLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSkillColorLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> colors_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Colors { get { return colors_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<SkillColor> colors_ = new Google.Protobuf.Collections.RepeatedField<SkillColor>();
        public Google.Protobuf.Collections.RepeatedField<SkillColor> Colors { get { return colors_; } }

        public DGSkillColorLoadPacket Clone() { return new DGSkillColorLoadPacket(this); }

        public DGSkillColorLoadPacket(DGSkillColorLoadPacket other) : this()
        {
            colors_.Add(other.colors_);
            colors_.Add(other.colors_);
        }

        public override bool Equals(object other) { return Equals(other as DGSkillColorLoadPacket); }
        
        public bool Equals(DGSkillColorLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSkillColorLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
