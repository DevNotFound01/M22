// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGEquipmentPageSelectPacket : IMessage<CGEquipmentPageSelectPacket>
    {
        private static readonly MessageParser<CGEquipmentPageSelectPacket> _parser = new MessageParser<CGEquipmentPageSelectPacket>(() => new CGEquipmentPageSelectPacket());
        
        public static MessageParser<CGEquipmentPageSelectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGEquipmentPageSelectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGEquipmentPageSelectPacket Clone() { return new CGEquipmentPageSelectPacket(this); }

        public CGEquipmentPageSelectPacket(CGEquipmentPageSelectPacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGEquipmentPageSelectPacket); }
        
        public bool Equals(CGEquipmentPageSelectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGEquipmentPageSelectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
