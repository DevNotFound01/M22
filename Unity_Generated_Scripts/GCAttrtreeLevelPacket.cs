// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAttrtreeLevelPacket : IMessage<GCAttrtreeLevelPacket>
    {
        private static readonly MessageParser<GCAttrtreeLevelPacket> _parser = new MessageParser<GCAttrtreeLevelPacket>(() => new GCAttrtreeLevelPacket());
        
        public static MessageParser<GCAttrtreeLevelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAttrtreeLevelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        public GCAttrtreeLevelPacket Clone() { return new GCAttrtreeLevelPacket(this); }

        public GCAttrtreeLevelPacket(GCAttrtreeLevelPacket other) : this()
        {
            id_ = other.id_;
            level_ = other.level_;
        }

        public override bool Equals(object other) { return Equals(other as GCAttrtreeLevelPacket); }
        
        public bool Equals(GCAttrtreeLevelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAttrtreeLevelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
