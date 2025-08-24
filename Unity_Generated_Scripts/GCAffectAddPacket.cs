// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAffectAddPacket : IMessage<GCAffectAddPacket>
    {
        private static readonly MessageParser<GCAffectAddPacket> _parser = new MessageParser<GCAffectAddPacket>(() => new GCAffectAddPacket());
        
        public static MessageParser<GCAffectAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAffectAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TPacketAffectElement elem_;
        public TPacketAffectElement Elem
        {
            get { return elem_; }
            set { elem_ = value; }
        }

        public GCAffectAddPacket Clone() { return new GCAffectAddPacket(this); }

        public GCAffectAddPacket(GCAffectAddPacket other) : this()
        {
            elem_ = other.elem_;
        }

        public override bool Equals(object other) { return Equals(other as GCAffectAddPacket); }
        
        public bool Equals(GCAffectAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAffectAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
