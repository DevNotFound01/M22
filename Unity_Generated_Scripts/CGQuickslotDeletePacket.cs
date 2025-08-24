// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGQuickslotDeletePacket : IMessage<CGQuickslotDeletePacket>
    {
        private static readonly MessageParser<CGQuickslotDeletePacket> _parser = new MessageParser<CGQuickslotDeletePacket>(() => new CGQuickslotDeletePacket());
        
        public static MessageParser<CGQuickslotDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGQuickslotDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        public CGQuickslotDeletePacket Clone() { return new CGQuickslotDeletePacket(this); }

        public CGQuickslotDeletePacket(CGQuickslotDeletePacket other) : this()
        {
            pos_ = other.pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGQuickslotDeletePacket); }
        
        public bool Equals(CGQuickslotDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGQuickslotDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
