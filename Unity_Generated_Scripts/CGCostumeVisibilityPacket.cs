// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGCostumeVisibilityPacket : IMessage<CGCostumeVisibilityPacket>
    {
        private static readonly MessageParser<CGCostumeVisibilityPacket> _parser = new MessageParser<CGCostumeVisibilityPacket>(() => new CGCostumeVisibilityPacket());
        
        public static MessageParser<CGCostumeVisibilityPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGCostumeVisibilityPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private bool visible_;
        public bool Visible
        {
            get { return visible_; }
            set { visible_ = value; }
        }

        public CGCostumeVisibilityPacket Clone() { return new CGCostumeVisibilityPacket(this); }

        public CGCostumeVisibilityPacket(CGCostumeVisibilityPacket other) : this()
        {
            type_ = other.type_;
            visible_ = other.visible_;
        }

        public override bool Equals(object other) { return Equals(other as CGCostumeVisibilityPacket); }
        
        public bool Equals(CGCostumeVisibilityPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGCostumeVisibilityPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
