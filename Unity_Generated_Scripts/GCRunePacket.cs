// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRunePacket : IMessage<GCRunePacket>
    {
        private static readonly MessageParser<GCRunePacket> _parser = new MessageParser<GCRunePacket>(() => new GCRunePacket());
        
        public static MessageParser<GCRunePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRunePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        public GCRunePacket Clone() { return new GCRunePacket(this); }

        public GCRunePacket(GCRunePacket other) : this()
        {
            vnum_ = other.vnum_;
        }

        public override bool Equals(object other) { return Equals(other as GCRunePacket); }
        
        public bool Equals(GCRunePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRunePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
