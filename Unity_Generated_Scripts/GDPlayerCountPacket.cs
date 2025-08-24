// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerCountPacket : IMessage<GDPlayerCountPacket>
    {
        private static readonly MessageParser<GDPlayerCountPacket> _parser = new MessageParser<GDPlayerCountPacket>(() => new GDPlayerCountPacket());
        
        public static MessageParser<GDPlayerCountPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerCountPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public GDPlayerCountPacket Clone() { return new GDPlayerCountPacket(this); }

        public GDPlayerCountPacket(GDPlayerCountPacket other) : this()
        {
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerCountPacket); }
        
        public bool Equals(GDPlayerCountPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerCountPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
