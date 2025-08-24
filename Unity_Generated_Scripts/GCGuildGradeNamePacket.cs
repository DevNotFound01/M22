// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildGradeNamePacket : IMessage<GCGuildGradeNamePacket>
    {
        private static readonly MessageParser<GCGuildGradeNamePacket> _parser = new MessageParser<GCGuildGradeNamePacket>(() => new GCGuildGradeNamePacket());
        
        public static MessageParser<GCGuildGradeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildGradeNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GCGuildGradeNamePacket Clone() { return new GCGuildGradeNamePacket(this); }

        public GCGuildGradeNamePacket(GCGuildGradeNamePacket other) : this()
        {
            index_ = other.index_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildGradeNamePacket); }
        
        public bool Equals(GCGuildGradeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildGradeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
