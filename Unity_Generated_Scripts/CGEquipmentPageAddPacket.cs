// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGEquipmentPageAddPacket : IMessage<CGEquipmentPageAddPacket>
    {
        private static readonly MessageParser<CGEquipmentPageAddPacket> _parser = new MessageParser<CGEquipmentPageAddPacket>(() => new CGEquipmentPageAddPacket());
        
        public static MessageParser<CGEquipmentPageAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGEquipmentPageAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGEquipmentPageAddPacket Clone() { return new CGEquipmentPageAddPacket(this); }

        public CGEquipmentPageAddPacket(CGEquipmentPageAddPacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGEquipmentPageAddPacket); }
        
        public bool Equals(CGEquipmentPageAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGEquipmentPageAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
