// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCInventoryMaxNumPacket : IMessage<GCInventoryMaxNumPacket>
    {
        private static readonly MessageParser<GCInventoryMaxNumPacket> _parser = new MessageParser<GCInventoryMaxNumPacket>(() => new GCInventoryMaxNumPacket());
        
        public static MessageParser<GCInventoryMaxNumPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCInventoryMaxNumPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint inv_type_;
        public uint InvType
        {
            get { return inv_type_; }
            set { inv_type_ = value; }
        }

        private uint max_num_;
        public uint MaxNum
        {
            get { return max_num_; }
            set { max_num_ = value; }
        }

        public GCInventoryMaxNumPacket Clone() { return new GCInventoryMaxNumPacket(this); }

        public GCInventoryMaxNumPacket(GCInventoryMaxNumPacket other) : this()
        {
            inv_type_ = other.inv_type_;
            max_num_ = other.max_num_;
        }

        public override bool Equals(object other) { return Equals(other as GCInventoryMaxNumPacket); }
        
        public bool Equals(GCInventoryMaxNumPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCInventoryMaxNumPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
