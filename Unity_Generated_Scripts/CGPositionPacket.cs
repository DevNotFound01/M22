// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPositionPacket : IMessage<CGPositionPacket>
    {
        private static readonly MessageParser<CGPositionPacket> _parser = new MessageParser<CGPositionPacket>(() => new CGPositionPacket());
        
        public static MessageParser<CGPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint position_;
        public uint Position
        {
            get { return position_; }
            set { position_ = value; }
        }

        public CGPositionPacket Clone() { return new CGPositionPacket(this); }

        public CGPositionPacket(CGPositionPacket other) : this()
        {
            position_ = other.position_;
        }

        public override bool Equals(object other) { return Equals(other as CGPositionPacket); }
        
        public bool Equals(CGPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
