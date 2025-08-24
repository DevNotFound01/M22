// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuickslotDelPacket : IMessage<GCQuickslotDelPacket>
    {
        private static readonly MessageParser<GCQuickslotDelPacket> _parser = new MessageParser<GCQuickslotDelPacket>(() => new GCQuickslotDelPacket());
        
        public static MessageParser<GCQuickslotDelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuickslotDelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        public GCQuickslotDelPacket Clone() { return new GCQuickslotDelPacket(this); }

        public GCQuickslotDelPacket(GCQuickslotDelPacket other) : this()
        {
            pos_ = other.pos_;
        }

        public override bool Equals(object other) { return Equals(other as GCQuickslotDelPacket); }
        
        public bool Equals(GCQuickslotDelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuickslotDelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
