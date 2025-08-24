// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGEquipmentPageDeletePacket : IMessage<CGEquipmentPageDeletePacket>
    {
        private static readonly MessageParser<CGEquipmentPageDeletePacket> _parser = new MessageParser<CGEquipmentPageDeletePacket>(() => new CGEquipmentPageDeletePacket());
        
        public static MessageParser<CGEquipmentPageDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGEquipmentPageDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGEquipmentPageDeletePacket Clone() { return new CGEquipmentPageDeletePacket(this); }

        public CGEquipmentPageDeletePacket(CGEquipmentPageDeletePacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGEquipmentPageDeletePacket); }
        
        public bool Equals(CGEquipmentPageDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGEquipmentPageDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
