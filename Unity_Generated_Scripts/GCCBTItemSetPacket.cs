// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCBTItemSetPacket : IMessage<GCCBTItemSetPacket>
    {
        private static readonly MessageParser<GCCBTItemSetPacket> _parser = new MessageParser<GCCBTItemSetPacket>(() => new GCCBTItemSetPacket());
        
        public static MessageParser<GCCBTItemSetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCBTItemSetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData data_;
        public TItemData Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        private uint cbt_pos_;
        public uint CbtPos
        {
            get { return cbt_pos_; }
            set { cbt_pos_ = value; }
        }

        public GCCBTItemSetPacket Clone() { return new GCCBTItemSetPacket(this); }

        public GCCBTItemSetPacket(GCCBTItemSetPacket other) : this()
        {
            data_ = other.data_;
            cbt_pos_ = other.cbt_pos_;
        }

        public override bool Equals(object other) { return Equals(other as GCCBTItemSetPacket); }
        
        public bool Equals(GCCBTItemSetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCBTItemSetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
