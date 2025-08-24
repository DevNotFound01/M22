// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildChangeExpPacket : IMessage<GCGuildChangeExpPacket>
    {
        private static readonly MessageParser<GCGuildChangeExpPacket> _parser = new MessageParser<GCGuildChangeExpPacket>(() => new GCGuildChangeExpPacket());
        
        public static MessageParser<GCGuildChangeExpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildChangeExpPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint exp_;
        public uint Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        public GCGuildChangeExpPacket Clone() { return new GCGuildChangeExpPacket(this); }

        public GCGuildChangeExpPacket(GCGuildChangeExpPacket other) : this()
        {
            level_ = other.level_;
            exp_ = other.exp_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildChangeExpPacket); }
        
        public bool Equals(GCGuildChangeExpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildChangeExpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
